using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Domain.Entities;
using System.Text.RegularExpressions;

namespace Backend_V02.Application.Services;

public class ChatbotService
{
    private readonly TurnoManagementService _turnoService;
    private readonly PacienteManagementService _pacienteService;
    private readonly EspecialistaManagementService _especialistaService;
    private readonly string _sesionFile;
    private List<ChatbotSession> _sesiones = new List<ChatbotSession>();

    public ChatbotService(
                            TurnoManagementService turnoService,
                            PacienteManagementService pacienteService,
                            EspecialistaManagementService especialistaService)
    {
        _turnoService = turnoService;
        _pacienteService = pacienteService;
        _especialistaService = especialistaService;
       
        _sesionFile = Path.Combine("..", "Backend_V02.Data", "Sources", "chatbot_sesionActuals.json");
        LoadSessions();
    }

    #region Manipulación del JSON
    private void LoadSessions()
    {
        if (File.Exists(_sesionFile))
        {
            var json = File.ReadAllText(_sesionFile);
            var loaded = JsonSerializer.Deserialize<List<ChatbotSession>>(json);
            _sesiones = loaded?.Where(s => s != null).ToList() ?? new List<ChatbotSession>();
        }
    }

    private void SaveSessions()
    {
        var json = JsonSerializer.Serialize(_sesiones, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_sesionFile, json);
    }
    #endregion

    #region Procesamiento del mensaje
    public async Task<ChatbotOutputDto> ProcessMessage(ChatbotInputDto input)
    {
        var sesionActual = GetSession(input.FromNumber);
        string reply = string.Empty;

        var msg = input.MessageBody.Trim().ToLower();
        if (msg == "menu" || msg == "salir" || msg == "cancelar" || msg == "hola" || msg == "inicio")
        {
            if (sesionActual.TempData.ContainsKey("PacienteId"))
            {
                sesionActual.CurrentStep = "Menu";

                SaveSessions();

                return new ChatbotOutputDto 
                { 
                    Reply = GetMenuOptions() 
                };
            }
            else
            {
                sesionActual.CurrentStep = "Identification";

                SaveSessions();

                return new ChatbotOutputDto 
                {
                    Reply = "¡Hola! 👋 Bienvenido al asistente virtual de MATSA.\nPara poder atenderte, por favor ingresa tu número de DNI (sin puntos):" 
                };
            }
        }

        #region Switch de manejadores
        switch (sesionActual.CurrentStep)
        {
            case "Identification":
                reply = await HandleIdentification(sesionActual, input.MessageBody);
                break;
            case "Menu":
                reply = await HandleMenu(sesionActual, input.MessageBody);
                break;
            case "Booking_SelectStudy":
                reply = await HandleBookingSelectStudy(sesionActual, input.MessageBody);
                break;
            case "Booking_SelectSpecialist":
                reply = await HandleBookingSelectSpecialist(sesionActual, input.MessageBody);
                break;
            case "Booking_SelectDate":
                reply = await HandleBookingSelectDate(sesionActual, input.MessageBody);
                break;
            case "Booking_SelectTimeSlot":
                reply = await HandleBookingSelectTimeSlot(sesionActual, input.MessageBody);
                break;
            case "Booking_Confirm":
                reply = await HandleBookingConfirm(sesionActual, input.MessageBody);
                break;
            case "Cancel_SelectTurno":
                reply = await HandleCancelSelectTurno(sesionActual, input.MessageBody);
                break;
            case "Cancel_Confirm":
                reply = await HandleCancelConfirm(sesionActual, input.MessageBody);
                break;
            default:
                sesionActual.CurrentStep = "Menu";
                SaveSessions();
                reply = "Ocurrió un error. Volviendo al menú principal.\n" + GetMenuOptions();
                break;
        }
        #endregion

        return new ChatbotOutputDto { Reply = reply };
    }
    #endregion

    #region Manejadores
    private async Task<string> HandleIdentification(ChatbotSession sesionActual, string message)
    {
        if (sesionActual.TempData.ContainsKey("PacienteId"))
        {
            sesionActual.CurrentStep = "Menu";
            SaveSessions();
            return "¡Hola de nuevo! " + GetMenuOptions();
        }

        // long dni; <-- Para guardar, en caso de que se ingrese, el DNI.

        if (!long.TryParse(message, out long dni))
        {
            return "¡Hola! 👋 Bienvenido al asistente virtual de MATSA.\nPara poder atenderte, por favor ingresa tu número de DNI (sin puntos):";
        }

        var pacientes = await _pacienteService.GetAllPacientes();
        var paciente = pacientes.FirstOrDefault(p => p.Dni == message.Trim());

        if (paciente == null)
        {
            return "No encontramos un paciente con ese DNI. Por favor, verifica el número e inténtalo de nuevo, o comunícate con un operador.";
        }

        sesionActual.TempData["PacienteId"] = paciente.Id.ToString();
        sesionActual.TempData["PacienteNombre"] = $"{paciente.Nombre} {paciente.Apellido}";
        sesionActual.CurrentStep = "Menu";
        SaveSessions();

        return $"¡Gracias {paciente.Nombre}! Te he identificado correctamente. ✅\n\n" + GetMenuOptions();
    }

    private async Task<string> HandleMenu(ChatbotSession sesionActual, string message)
    {
        await Task.CompletedTask;
        
        switch (message.Trim())
        {
            case "1":
                sesionActual.CurrentStep = "Booking_SelectStudy";
                SaveSessions();
                return GetStudyOptions();
            case "2":
                return await GetPendingTurnos(sesionActual);
            case "3":
                return await StartCancelFlow(sesionActual);
            case "4":
                return "Para hablar con un administrativo, por favor comunícate a nuestro número oficial: 📞 3814555000.\n\n¿Deseas realizar otra operación? (Si/No)";
            case "5":
                return "¡Gracias por comunicarte con MATSA! 👋 Que tengas un buen día.";
            case "Si":
            case "si":
                return GetMenuOptions();
            case "No":
            case "no":
                {
                    _sesiones.Remove(sesionActual);
                    SaveSessions();
                    return "¡Gracias por comunicarte con MATSA! 👋 Que tengas un buen día.";
                }

            default:
                return "Opción no válida. " + GetMenuOptions();
        }
    }

    private async Task<string> HandleBookingSelectStudy(ChatbotSession sesionActual, string message)
    {
        if (int.TryParse(message, out int index) && index > 0 && index <= Enum.GetValues(typeof(Estudio)).Length)
        {
            var estudio = (Estudio)(index - 1);
            sesionActual.TempData["SelectedEstudio"] = estudio.ToString();

            var especialistas = (await _especialistaService.GetAllEspecialistas())
                                .Where(e => e.Especialidad == estudio)
                                .ToList();

            string estudioLegible = Regex.Replace(estudio.ToString(), "(\\B[A-Z])", " $1");
            estudioLegible = estudioLegible.Replace("Ecografia5 D", "Ecografia 5D");

            if (!especialistas.Any())
            {
                return $"Has elegido: {estudioLegible}. 🏥\nLo sentimos, no hay especialistas disponibles para este estudio en este momento. Por favor elige otro estudio.\n\n" + GetStudyOptions();
            }

            sesionActual.CurrentStep = "Booking_SelectSpecialist";
            SaveSessions();

            var sb = new StringBuilder($"Has elegido: {estudioLegible}. 🏥\n¿Qué especialista quieres elegir? Responde con el número:\n\n");
            for (int i = 0; i < especialistas.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {especialistas[i].Nombre} {especialistas[i].Apellido}");
            }

            return sb.ToString();
        }
        return "Opción no válida. " + GetStudyOptions();
    }

    private async Task<string> HandleBookingSelectSpecialist(ChatbotSession sesionActual, string message)
    {
        var estudioString = sesionActual.TempData["SelectedEstudio"];
        if (Enum.TryParse<Estudio>(estudioString, out var estudio))
        {
            var especialistas = (await _especialistaService.GetAllEspecialistas())
                                .Where(e => e.Especialidad == estudio)
                                .ToList();

            if (int.TryParse(message, out int index) && index > 0 && index <= especialistas.Count)
            {
                var especialista = especialistas[index - 1];
                sesionActual.TempData["SelectedEspecialistaId"] = especialista.Id.ToString();
                sesionActual.TempData["SelectedEspecialistaName"] = $"{especialista.Nombre} {especialista.Apellido}";

                sesionActual.CurrentStep = "Booking_SelectDate";
                SaveSessions();

                return $"Has elegido al Dr./Dra. {especialista.Apellido}. 👨‍⚕️\nPor favor, escribe la fecha deseada (Formato: DD/MM/AAAA):";
            }
            return "Opción no válida. Por favor selecciona un número de la lista anterior.";
        }
        return "Error al recuperar el estudio seleccionado. Volviendo al menú.";
    }

    private async Task<string> HandleBookingSelectDate(ChatbotSession sesionActual, string message)
    {
        await Task.CompletedTask;
        if (DateTime.TryParse(message, out DateTime fecha))
        {
            sesionActual.TempData["SelectedDate"] = fecha.ToString("yyyy-MM-dd");

            var slots = new List<string> { "09:00", "10:00", "11:00", "14:00", "15:00", "16:00" }; // Persiste, por ahora. Pero la lógica está bien implementada.
            sesionActual.TempData["AvailableSlots"] = JsonSerializer.Serialize(slots);

            sesionActual.CurrentStep = "Booking_SelectTimeSlot";
            SaveSessions();

            var sb = new StringBuilder($"Estos son los horarios sugeridos para el {fecha:dd/MM/yyyy}. Responde con el número de la opción:\n\n");
            for (int i = 0; i < slots.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {slots[i]}");
            }
            return sb.ToString();
        }
        return "Formato de fecha no válido. Por favor usa DD/MM/AAAA (ej: 12/12/2025).";
    }

    private async Task<string> HandleBookingSelectTimeSlot(ChatbotSession sesionActual, string message)
    {
        await Task.CompletedTask;
        if (sesionActual.TempData.ContainsKey("AvailableSlots"))
        {
            var slots = JsonSerializer.Deserialize<List<string>>(sesionActual.TempData["AvailableSlots"]) ?? new List<string>();

            if (int.TryParse(message, out int index) && index > 0 && index <= slots.Count)
            {
                var time = slots[index - 1];
                var dateStr = sesionActual.TempData["SelectedDate"];
                var fullDateTime = DateTime.Parse($"{dateStr} {time}");

                sesionActual.TempData["SelectedFullDate"] = fullDateTime.ToString("o");
                sesionActual.CurrentStep = "Booking_Confirm";
                SaveSessions();

                string estudio = sesionActual.TempData["SelectedEstudio"];
                string especialista = sesionActual.TempData["SelectedEspecialistaName"];

                return $"Has elegido: {estudio}, con el especialista {especialista}, el día {fullDateTime:dd/MM/yyyy} a las {fullDateTime:HH:mm}hs.\n\n" +
                       "¿Deseas confirmar el turno? (Si/No)";
            }
            return "Opción no válida. Por favor selecciona un número de la lista de horarios.";
        }
        return "Error al recuperar horarios. Volviendo al menú.";
    }

    private async Task<string> HandleBookingConfirm(ChatbotSession sesionActual, string message)
    {
        if (message.ToLower() == "si")
        {
            var turnoDto = new TurnoDto
            {
                PacienteId = Guid.Parse(sesionActual.TempData["PacienteId"]),
                EspecialistaId = Guid.Parse(sesionActual.TempData["SelectedEspecialistaId"]),
                FechaHora = DateTime.Parse(sesionActual.TempData["SelectedFullDate"]),
                Estado = EstadoTurno.Pendiente
            };

            await _turnoService.CreateTurno(turnoDto);

            sesionActual.CurrentStep = "Menu";
            var pid = sesionActual.TempData["PacienteId"];
            var pName = sesionActual.TempData["PacienteNombre"];
            sesionActual.TempData.Clear();
            sesionActual.TempData["PacienteId"] = pid;
            sesionActual.TempData["PacienteNombre"] = pName;

            SaveSessions();

            return "¡Listo! ✅ Turno confirmado. Te esperamos.\n\n¿Deseas realizar otra operación? (Si/No)";
        }
        else
        {
            sesionActual.CurrentStep = "Menu";
            SaveSessions();
            return "Turno cancelado. " + GetMenuOptions();
        }
    }

    private async Task<string> HandleCancelSelectTurno(ChatbotSession sesionActual, string message)
    {
        var turnos = await _turnoService.GetAllTurnos();
        var myTurnos = turnos.Where(t => t.PacienteId.ToString() == sesionActual.TempData["PacienteId"]).ToList();

        if (int.TryParse(message, out int index) && index > 0 && index <= myTurnos.Count)
        {
            var turno = myTurnos[index - 1];
            sesionActual.TempData["TurnoToCancelId"] = turno.Id.ToString();

            sesionActual.CurrentStep = "Cancel_Confirm";
            SaveSessions();

            return "Voy a cancelar el turno. ¿Deseas continuar? (Si/No)";
        }
        return "Opción no válida. Por favor selecciona un número de la lista.";
    }

    private async Task<string> HandleCancelConfirm(ChatbotSession sesionActual, string message)
    {
        if (message.ToLower() == "si")
        {
            if (sesionActual.TempData.ContainsKey("TurnoToCancelId"))
            {
                var id = Guid.Parse(sesionActual.TempData["TurnoToCancelId"]);
                await _turnoService.DeleteTurno(id);
            }

            sesionActual.CurrentStep = "Menu";
            sesionActual.TempData.Remove("TurnoToCancelId");
            SaveSessions();

            return "¡Listo! 🗑️ El turno fue cancelado.\n\n¿Deseas realizar otra operación? (Si/No)";
        }
        else
        {
            sesionActual.CurrentStep = "Menu";
            SaveSessions();
            return "Operación cancelada. " + GetMenuOptions();
        }
    }
    #endregion

    #region Getters y Helpers
    private ChatbotSession GetSession(string phoneNumber)
    {
        var sesionActual = _sesiones.FirstOrDefault(s => s.PhoneNumber == phoneNumber);
        if (sesionActual == null)
        {
            sesionActual = new ChatbotSession { PhoneNumber = phoneNumber, CurrentStep = "Identification" };
            _sesiones.Add(sesionActual);
            SaveSessions();
        }

        return sesionActual;
    }

    private string GetMenuOptions()
    {
        return "¿En qué puedo ayudarte hoy? Responde con el número de la opción:\n\n" +
               "1️⃣ Solicitar un nuevo turno\n" +
               "2️⃣ Ver mis turnos pendientes\n" +
               "3️⃣ Cancelar un turno pendiente\n" +
               "4️⃣ Hablar con un operador\n" +
               "5️⃣ Salir";
    }

    private string GetStudyOptions()
    {
        var sb = new StringBuilder("¿Qué tipo de estudio quieres realizar? Responde con el número de la opción:\n\n");
        var estudios = Enum.GetValues(typeof(Estudio)).Cast<Estudio>().ToList();
        for (int i = 0; i < estudios.Count; i++)
        {
            string nombreLegible = Regex.Replace(estudios[i].ToString(), "(\\B[A-Z])", " $1");
            nombreLegible = nombreLegible.Replace("Ecografia5 D", "Ecografia 5D");
            sb.AppendLine($"{i + 1}. {nombreLegible}");
        }
        return sb.ToString();
    }

    private async Task<string> GetPendingTurnos(ChatbotSession sesionActual)
    {
        var turnos = await _turnoService.GetAllTurnos();
        var myTurnos = turnos.Where(t => t.PacienteId.ToString() == sesionActual.TempData["PacienteId"]).ToList();

        if (!myTurnos.Any())
        {
            return "No tienes turnos pendientes. 🤷‍♂️\n\n" + GetMenuOptions();
        }

        var sb = new StringBuilder("📅 Tus turnos pendientes:\n\n");
        foreach (var t in myTurnos)
        {
            var esp = await _especialistaService.GetEspecialistaById(t.EspecialistaId);
            sb.AppendLine($"- {t.FechaHora:dd/MM/yyyy HH:mm} con {esp?.Nombre} {esp?.Apellido}");
        }

        sb.AppendLine("\n¿Deseas realizar otra operación? (Si/No)");

        return sb.ToString();
    }

    private async Task<string> StartCancelFlow(ChatbotSession sesionActual)
    {
        var turnos = await _turnoService.GetAllTurnos();
        var myTurnos = turnos.Where(t => t.PacienteId.ToString() == sesionActual.TempData["PacienteId"]).ToList();

        if (!myTurnos.Any())
        {
            return "No tienes turnos para cancelar. 🤷‍♂️\n\n" + GetMenuOptions();
        }

        sesionActual.CurrentStep = "Cancel_SelectTurno";
        
        SaveSessions();

        var sb = new StringBuilder("¿Qué turno quieres cancelar? Responde con el número:\n\n");
        for (int i = 0; i < myTurnos.Count; i++)
        {
            var esp = await _especialistaService.GetEspecialistaById(myTurnos[i].EspecialistaId);
            sb.AppendLine($"{i + 1}. {myTurnos[i].FechaHora:dd/MM/yyyy HH:mm} con {esp?.Nombre} {esp?.Apellido}");
        }
        return sb.ToString();
    }
    #endregion

}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Backend_V02.Domain.Entities;
using Backend_V02.Domain.Interfaces;

namespace Backend_V02.Data.Repositories;

public class Persistencia : IRepository
{
    private List<Turno>? _turnos;
    private List<Paciente>? _pacientes;
    private List<Especialista>? _especialistas;

    public Persistencia()
    {
        LoadTurnos();
        LoadPacientes();
        LoadEspecialistas();
    }

    #region Extracción de datos del JSON
    public void LoadTurnos()
    {
        var path = "..//Backend_V02.Data/Sources/turnos.json";
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path);
            _turnos = JsonSerializer.Deserialize<List<Turno>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            });
        }
        else
        {
            _turnos = new List<Turno>();
        }
    }

    public void LoadPacientes()
    {
        var path = "..//Backend_V02.Data/Sources/pacientes.json";
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path);
            _pacientes = JsonSerializer.Deserialize<List<Paciente>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        else
        {
            _pacientes = new List<Paciente>();
        }
    }

    public void LoadEspecialistas()
    {
        var path = "..//Backend_V02.Data/Sources/especialistas.json";
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path);
            _especialistas = JsonSerializer.Deserialize<List<Especialista>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            });
        }
        else
        {
            _especialistas = new List<Especialista>();
        }
    }
    #endregion

    #region Getter y Setter del JSON
    private List<T> GetList<T>() where T : EntityBase
    {
        if (typeof(T) == typeof(Turno)) return _turnos as List<T> ?? new List<T>();
        if (typeof(T) == typeof(Paciente)) return _pacientes as List<T> ?? new List<T>();
        if (typeof(T) == typeof(Especialista)) return _especialistas as List<T> ?? new List<T>();
        throw new NotSupportedException($"Tipo {typeof(T).Name} no soportado en Persistencia.");
    }

    private void SetList<T>(List<T> list) where T : EntityBase
    {
        if (typeof(T) == typeof(Turno)) _turnos = list as List<Turno>;
        else if (typeof(T) == typeof(Paciente)) _pacientes = list as List<Paciente>;
        else if (typeof(T) == typeof(Especialista)) _especialistas = list as List<Especialista>;
        else throw new NotSupportedException($"Tipo {typeof(T).Name} no soportado en Persistencia.");

        SaveChanges<T>();
    }
    #endregion

    private void SaveChanges<T>() where T : EntityBase
    {
        string path = "";
        object data = null;

        if (typeof(T) == typeof(Turno))
        {
            path = "..//Backend_V02.Data/Sources/turnos.json";
            data = _turnos;
        }
        else if (typeof(T) == typeof(Paciente))
        {
            path = "..//Backend_V02.Data/Sources/pacientes.json";
            data = _pacientes;
        }
        else if (typeof(T) == typeof(Especialista))
        {
            path = "..//Backend_V02.Data/Sources/especialistas.json";
            data = _especialistas;
        }

        if (!string.IsNullOrEmpty(path) && data != null)
        {
            var options = new JsonSerializerOptions { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
            var json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }
    }

    public async Task<T?> GetById<T>(Guid id, params string[] include) where T : EntityBase
    {
        return await Task.FromResult(GetList<T>().FirstOrDefault(e => e.Id == id));
    }

    public async Task<IEnumerable<T>?> GetAll<T>(params string[] include) where T : EntityBase
    {
        return await Task.FromResult(GetList<T>());
    }

    public async Task<T?> First<T>(Expression<Func<T, bool>> predicate, params string[] include) where T : EntityBase
    {
        return await Task.FromResult(GetList<T>().AsQueryable().FirstOrDefault(predicate));
    }

    public async Task<IEnumerable<T>?> GetFiltered<T>(Expression<Func<T, bool>> predicate, params string[] include) where T : EntityBase
    {
        return await Task.FromResult(GetList<T>().AsQueryable().Where(predicate).ToList());
    }

    public async Task<T> Add<T>(T entity) where T : EntityBase
    {
        var list = GetList<T>();
        list.Add(entity);
        SetList(list);
        return await Task.FromResult(entity);
    }

    public async Task<T> Update<T>(T entity) where T : EntityBase
    {
        var list = GetList<T>();
        var index = list.FindIndex(e => e.Id == entity.Id);
        if (index >= 0)
        {
            list[index] = entity;
            SetList(list);
        }
        return await Task.FromResult(entity);
    }

    public async Task<T> Delete<T>(T entity) where T : EntityBase
    {
        var list = GetList<T>();
        list.RemoveAll(e => e.Id == entity.Id);
        SetList(list);
        return await Task.FromResult(entity);
    }

    public IQueryable<T> Query<T>() where T : EntityBase
    {
        return GetList<T>().AsQueryable();
    }

}
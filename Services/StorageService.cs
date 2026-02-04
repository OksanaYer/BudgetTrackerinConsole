using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BudgetTracker.Models;

namespace BudgetTracker.Services;

public class StorageService
{
    private string dataDir;

    public string DataDirectory => dataDir;

    public StorageService(string dataDirFromProgram)
    {
        dataDir = dataDirFromProgram;
    }

    // load day
    public List<Transaction> LoadDay(DateOnly date)
    {
        string fileName = date.ToString("yyyy-MM-dd") + ".json";
        string fullPath = Path.Combine(dataDir, fileName);

        if (File.Exists(fullPath) == false)
        {
            return new List<Transaction>();
        }

        try
        {
            string jsonText = File.ReadAllText(fullPath);
            return JsonSerializer.Deserialize<List<Transaction>>(jsonText) ?? new List<Transaction>();
        }
        catch (JsonException)
        {
            CatchErrors.Json(fullPath);
            return new List<Transaction>();
        }
        catch (IOException)
        {
            CatchErrors.Io("read", fullPath);
            return new List<Transaction>();
        }
    }

    // save day
    public void SaveDay(DateOnly date, List<Transaction> transactions)
    {
        string fileName = date.ToString("yyyy-MM-dd") + ".json";
        string fullPath = Path.Combine(dataDir, fileName);

        try
        {
            string jsonText = JsonSerializer.Serialize(transactions, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(fullPath, jsonText);
        }
        catch (IOException)
        {
            CatchErrors.Io("write", fullPath);
        }
    }

    // append
    public void AppendTransaction(Transaction tx)
    {
        List<Transaction> list = LoadDay(tx.Date);
        list.Add(tx);
        SaveDay(tx.Date, list);
    }

    // load range
    public List<Transaction> LoadRange(DateOnly from, DateOnly to)
    {
        List<Transaction> result = new List<Transaction>();
        DateOnly current = from;

        while (current <= to)
        {
            List<Transaction> dayList = LoadDay(current);

            foreach (Transaction t in dayList)
            {
                result.Add(t);
            }

            current = current.AddDays(1);
        }

        return result;
    }

    // remove by id
    public bool RemoveById(Guid id)
    {
        string[] files;

        try
        {
            files = Directory.GetFiles(dataDir, "*.json");
        }
        catch (IOException)
        {
            CatchErrors.Io("read folder", dataDir);
            return false;
        }

        foreach (string filePath in files)
        {
            List<Transaction> list;

            try
            {
                string jsonText = File.ReadAllText(filePath);
                list = JsonSerializer.Deserialize<List<Transaction>>(jsonText) ?? new List<Transaction>();
            }
            catch (JsonException)
            {
                CatchErrors.Json(filePath);
                continue;
            }
            catch (IOException)
            {
                CatchErrors.Io("read", filePath);
                continue;
            }

            int index = list.FindIndex(t => t.Id == id);

            if (index == -1)
            {
                continue;
            }

            list.RemoveAt(index);

            try
            {
                string newJson = JsonSerializer.Serialize(list, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, newJson);
                return true;
            }
            catch (IOException)
            {
                CatchErrors.Io("write", filePath);
                return false;
            }
        }

        return false;
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using GameBattleSystem.Exceptions;
using GameBattleSystem.Interfaces;

namespace GameBattleSystem.Services
{
    /// <summary>
    /// Generic class (Week 6) that saves and loads a List of any record type T as a JSON file
    /// (Week 7). File problems are turned into a DataFileException so the caller can decide
    /// how to recover (Week 4: classes throw exceptions, the calling code handles them).
    /// </summary>
    public class JsonRepository<T> : IRepository<T>
    {
        private readonly string filePath;

        public JsonRepository(string filePath)
        {
            this.filePath = filePath;
        }

        public string FilePath
        {
            get { return filePath; }
        }

        public List<T> LoadAll()
        {
            string fileName = Path.GetFileName(filePath);
            try
            {
                string json = File.ReadAllText(filePath);
                List<T> items = JsonSerializer.Deserialize<List<T>>(json);
                if (items == null)
                {
                    throw new DataFileException("The file " + fileName + " does not contain a list of records.");
                }
                return items;
            }
            catch (FileNotFoundException ex)
            {
                throw new DataFileException("The file " + fileName + " was not found.", ex);
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new DataFileException("The folder for " + fileName + " was not found.", ex);
            }
            catch (JsonException ex)
            {
                throw new DataFileException("The file " + fileName + " is empty or malformed: " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new DataFileException("The file " + fileName + " could not be read: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new DataFileException("No permission to read the file " + fileName + ".", ex);
            }
        }

        public void SaveAll(List<T> items)
        {
            string fileName = Path.GetFileName(filePath);
            try
            {
                string folder = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(items, options);
                File.WriteAllText(filePath, json);
            }
            catch (IOException ex)
            {
                throw new DataFileException("The file " + fileName + " could not be saved: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new DataFileException("No permission to save the file " + fileName + ".", ex);
            }
        }
    }
}

using LanguageSchoolProject;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class SchoolManager
{
    public List<Student> Students { get; set; } = new List<Student>();
    private string filePath = "database.json";

    public void LoadData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            Students = JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
        }

        if (Students == null)
        {
            Students = new List<Student>();
        }
    }

    public void SaveData()
    {
        string json = JsonConvert.SerializeObject(Students, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }

    public List<Student> SearchByLastName(string lastName)
    {
        return Students.Where(s => s.LastName.ToLower().Contains(lastName.ToLower())).ToList();
    }

    public List<Student> GetDebtors()
    {
        return Students.Where(s => s.GetDebt() > 0).ToList();
    }
}
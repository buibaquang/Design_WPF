using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Bonding_Vision.Model
{
    public class Model
    {
        public string Current_model { get; set;}
        public List<ModelConfig> List_model = new List<ModelConfig>();
        public string Model_select = "";
    }
    public class ModelConfig
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Model_name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Version { get; set; }
        public string Tags { get; set; }

        public string Created_By { get; set; }
        public string Created_Date { get; set; }

        public string Camera_Name { get; set; }
        public string Camera_Category { get; set; }
        public string Camera_Version { get; set; }
        public string Camera_Tags { get; set; }

        public string Save_Path { get; set; }
        public string File_Format { get; set; }
        public int Quality { get; set; }
        public bool Auto_Save { get; set; }
    }
    public static class Config_Model
    {
        public static Model model = new Model();

        public static void SaveToJson(string filePath)
        {
            string json = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public static Model LoadFromJson(string filePath)
        {
            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<Model>(json);
        }

        public static void Delete_model()
        {
            string current_model= model.Current_model;
            string model_select = model.Model_select;
            string path_fodel_model=Manager_path.Manager_path.path_manager+
                "\\"+ model_select;
            if (Directory.Exists(path_fodel_model))
            {
                Directory.Delete(path_fodel_model, true);
            }
            //int index = model.List_model.IndexOf(model_select);
            //if (index != -1)
            //{
            //    model.List_model.Remove(model_select);
            //    string path_manager = Manager_path.Manager_path.path_manager;
            //    string path_model = path_manager + "\\model.json";
            //    Config_Model.SaveToJson(path_model);
            //}
        }
    }
}

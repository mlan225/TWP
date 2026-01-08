using System;
using System.Collections.Generic;
using System.Text;

namespace TWPApp.Models
{
    public class Message
    {
        //public int Id { get; set; }
        //public string? Content { get; set; }

        //modifying the messages model to account for mock api calls for testing

        //MOCK API PROPERTIES
        public int userId { get; set; }
        public int id { get; set; }
        public string title { get; set; }
    }
}

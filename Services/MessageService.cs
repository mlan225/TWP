using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace TWPApp.Services
{
    public class MessageService
    {
        HttpClient httpClient;

        public MessageService()
        {
            httpClient = new HttpClient();
        }

        List<Message> messageList = new();

        public async Task<List<Message>> GetMessages()
        {
            if(messageList.Count > 0)
                return messageList;

            //using mock API for demo purposes: https://jsonplaceholder.typicode.com/
            var url = "https://jsonplaceholder.typicode.com/todos/";

            var response = await httpClient.GetAsync(url);

            if(response.IsSuccessStatusCode)
            {
                messageList = await response.Content.ReadFromJsonAsync<List<Message>>();
                //hardcode remove items from list to work with less data
            }

            return messageList;
        }
    }
}

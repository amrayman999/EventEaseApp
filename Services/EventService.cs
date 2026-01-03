using System;
using System.Collections.Generic;
using EventEaseApp.Models;

namespace EventEaseApp.Services
{
    public class EventService
    {
        private List<EventModel> _events = new List<EventModel>
        {
            new EventModel { Id = 1, Name = "Annual Conference", Date = DateTime.Now.AddDays(30), Location = "New York, NY", Description = "A gathering of industry leaders." },
            new EventModel { Id = 2, Name = "Product Launch", Date = DateTime.Now.AddDays(10), Location = "San Francisco, CA", Description = "Launch of our new product line." },
            new EventModel { Id = 3, Name = "Networking Night", Date = DateTime.Now.AddDays(5), Location = "Chicago, IL", Description = "An evening of networking." }
        };

        public IEnumerable<EventModel> GetAll() => _events;

        public EventModel? GetById(int id) => _events.Find(e => e.Id == id);
    }
}

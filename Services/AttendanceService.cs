using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using EventEaseApp.Models;

namespace EventEaseApp.Services
{
    public class AttendanceService
    {
        private readonly ConcurrentDictionary<int, List<RegistrationModel>> _attendees = new();

        public event Action? OnChange;

        public IEnumerable<RegistrationModel> GetAttendees(int eventId)
        {
            if (_attendees.TryGetValue(eventId, out var list)) return list;
            return new List<RegistrationModel>();
        }

        public int GetCount(int eventId) => GetAttendees(eventId)?.Count() ?? 0;

        public void AddAttendance(RegistrationModel reg)
        {
            if (reg.EventId is null) return;
            var list = _attendees.GetOrAdd(reg.EventId.Value, _ => new List<RegistrationModel>());
            lock (list)
            {
                list.Add(reg);
            }
            Notify();
        }

        private void Notify() => OnChange?.Invoke();
    }
}

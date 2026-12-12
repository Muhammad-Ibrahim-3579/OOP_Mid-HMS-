using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.Entities
{
    internal class AvailabilitySchedule
    {
     
            public List<string> Slots { get; set; } = new();
            public List<bool> IsBooked { get; set; } = new();

            public void AddSlot(string slot) { Slots.Add(slot); IsBooked.Add(false); }
            public void ClearSlots() { Slots.Clear(); IsBooked.Clear(); }

            public bool BookSlot(int index)
            {
                if (index < 0 || index >= Slots.Count || IsBooked[index]) return false;
                IsBooked[index] = true;
                return true;
            }

            public void FreeSlot(string slotTime)
            {
                int idx = Slots.IndexOf(slotTime);
                if (idx >= 0) IsBooked[idx] = false;
            }

            public List<string> GetFreeSlots()
            {
                var free = new List<string>();
                for (int i = 0; i < Slots.Count; i++)
                    if (!IsBooked[i]) free.Add(Slots[i]);
                return free;
            }

            // slot1~true;slot2~false
            public string Serialize()
            {
                var parts = new List<string>();
                for (int i = 0; i < Slots.Count; i++)
                    parts.Add($"{Slots[i]}~{IsBooked[i]}");
                return string.Join(";", parts);
            }

            public static AvailabilitySchedule Deserialize(string s)
            {
                var sched = new AvailabilitySchedule();
                if (string.IsNullOrWhiteSpace(s)) return sched;
                foreach (var part in s.Split(';'))
                {
                    var kv = part.Split('~');
                    if (kv.Length == 2) { sched.Slots.Add(kv[0]); sched.IsBooked.Add(kv[1] == "True"); }
                }
                return sched;
            }
        }
    }


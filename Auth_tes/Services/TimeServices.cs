using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth_tes.Services
{
    internal class TimeServices
    {
        //Возвращает приветствие в зависимости от текущего времени суток
        public static string GetGreeting()
        {
            var currentTime = DateTime.Now.TimeOfDay;
            //var currentTime = new TimeSpan(09, 30, 0);

            if (currentTime >= new TimeSpan(10, 0, 0) && currentTime <= new TimeSpan(12, 0, 0))
                return "Доброе утро";
            else if (currentTime >= new TimeSpan(12, 1, 0) && currentTime <= new TimeSpan(17, 0, 0))
                return "Добрый день";
            else if (currentTime >= new TimeSpan(17, 1, 0) && currentTime <= new TimeSpan(19, 0, 0))
                return "Добрый вечер";
            else
                return "Добро пожаловать";
        }
        // Проверяет, находится ли текущее время в рабочих часах (10:00 - 19:00)
        public static bool isWorkHours()
        {
           
            var currentTime = DateTime.Now.TimeOfDay;
            //var currentTime = new TimeSpan(09, 30, 0);
            return currentTime >= new TimeSpan(10, 0, 0) && currentTime <= new TimeSpan(19, 0, 0);
        }
    }
}

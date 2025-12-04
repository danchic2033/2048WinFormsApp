using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048ClassLibrery
{
    public class Rules
    {
        public string Text;

        public static List<string> GetRulesList()
        {
            var rulesList = new List<string>();
            rulesList.Add("Перемещай плитки вверх, вниз, влево или вправо с помощью стрелок на клавиатуре.");
            rulesList.Add("При движении все плитки сдвигаются в выбранном направлении.");
            rulesList.Add("Одинаковые плитки при столкновении объединяются в одну с суммой значений.");
            rulesList.Add("После каждого хода появляется новая плитка со значением 2 или 4.");
            rulesList.Add("Цель — создать плитку с числом 2048.");
            rulesList.Add("Игра заканчивается, когда больше нельзя сделать ход.");

            return rulesList;
        }
    }
}

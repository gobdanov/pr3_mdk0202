using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Classes
{
    public class ViewModelGames
    {
        public Snakes SnakesPlayers { get; set; }
        public string Name { get; set; }
        public Snakes.Point Points = new Snakes.Point();
        public int Top = 0;
        public int IdSnake { get; set; }
    }
}

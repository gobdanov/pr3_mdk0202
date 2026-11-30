using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Classes
{
    public class ViewModelWorld
    {
        public List<ViewModelGames> AllGames { get; set; } = new List<ViewModelGames>();
        public List<Snakes.Point> Apples { get; set; } = new List<Snakes.Point>();
    }
}

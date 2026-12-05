using System;

using System.Text;
using System.Threading.Tasks;

namespace Akvelon_Coding_task
{
    public class Result
    {
        public string outputString { get; set; } = "";

        public int fizzCount { get; set; }

        public int buzzCount { get; set; }

        public int fizzBuzzCount { get; set; }

        public int totalCount =>
            fizzCount + buzzCount + fizzBuzzCount;
    }
}

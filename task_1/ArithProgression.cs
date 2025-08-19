using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    class ArithProgression : ISeries
    {
        int start_value;
        int current_value;
        int step;
        public int GetNext()
        {
            current_value += step;
            return current_value;
        }

        public void Reset()
        {
            current_value = start_value;
        }

        public void SetStart(int x)
        {
            start_value = x;
            current_value = start_value;
        }
        public void SetStep(int s)
        {
            step = s;
        }
    }
}

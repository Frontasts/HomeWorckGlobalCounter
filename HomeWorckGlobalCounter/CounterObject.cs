using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckGlobalCounter
{
    public class CounterObject
    {
        private static int _instanceCount;

        private string _name;

        public CounterObject(string name)
        {
            _name = name;
            _instanceCount = _instanceCount + 1;
        }

        public static int GetInstanceCount()
        {
            return _instanceCount;
        }

        public string GetInfo()
        {
            return $"Объект:{_name}, создан: {_instanceCount} раз";
        }
    }
}

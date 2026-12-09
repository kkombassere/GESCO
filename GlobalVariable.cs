using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GlobalVariables
{
    public static class Globals
    {
        // parameterless constructor required for static class
        static Globals() { GlobalGESCO=""; } // default value

        // public get, and private set for strict access control
        public static string GlobalGESCO { get; private set; }

        // GlobalInt can be changed only via this method
        public static void SetGlobalGescoStatus(string newVar)
        {
            GlobalGESCO = newVar;
        }
    }
}
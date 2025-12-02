using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace CustomExtensions
{
    public static class StringExtentions
    {
        public static void FancyDebug(this string str)
        {
            Debug.LogFormat("This string contains {0} characters.", str.Length);
        }
    }
}
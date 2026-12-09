using System;
using System.Collections.Generic;
using System.Text;

namespace ShopList.Maui.Data.Configuration
{
    public static class Constant
    {
        public const string DatabaseFilename = "ShopList.db3";
        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Zen.DbAccess.Standard.Attributes
{
    public class DataTableColumnAttribute : Attribute
    {
        public string ColumnName { get; set; } = null!;

        public DataTableColumnAttribute(string columnName)
        {
            ColumnName = columnName;
        }
    }
}

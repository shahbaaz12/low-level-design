using BMS.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.DTOs
{
    public class GlobalResponseDTO<T>
    {
        public T data { get; set; }
        public int status { get; set; }

     
    }
}

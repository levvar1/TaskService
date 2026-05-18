using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskMessageBroker.Core.Models
{

    public enum TaskState { New, InProgress, Completed, Retrying, Failed }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sfScheduler___not_showing_all_events.Features
{
    public interface INavigationService
    {
        Task NavigateToAsync(string route, IDictionary<string, object> parameters = null, bool animate = false);
        Task NavigateBackAsync(IDictionary<string, object> parameters = null, bool animate = false);
        Task NavigateAndClearStack(string route, IDictionary<string, object> parameters = null, bool animate = false);
    }
}

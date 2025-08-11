using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sfScheduler___not_showing_all_events.Features
{
    internal class NavigationService : INavigationService
    {
        public async Task NavigateToAsync(string route, IDictionary<string, object> parameters = null, bool animate = false)
        {

            if (parameters != null)
            {
                await Shell.Current.GoToAsync(route, animate, parameters);
            }
            else
            {
                await Shell.Current.GoToAsync(route, animate);
            }
        }

        public async Task NavigateBackAsync(IDictionary<string, object> parameters = null, bool animate = false)
        {
            if (parameters != null)
            {
                await Shell.Current.GoToAsync($"..", animate, parameters);
            }
            else
            {
                await Shell.Current.GoToAsync("..", animate);
            }
        }

        public async Task NavigateAndClearStack(string route, IDictionary<string, object> parameters = null, bool animate = false)
        {
            await Shell.Current.Navigation.PopToRootAsync();
            if (parameters != null)
            {
                await Shell.Current.GoToAsync(route, animate, parameters);
            }
            else
            {
                await Shell.Current.GoToAsync(route, animate);
            }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MvcApp.Controllers
{
    public class FullNamePropertyFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            foreach (var propertyInfo in GetPropertiesToActivate(context.Controller.GetType()))
            {
                propertyInfo.SetValue(context.Controller, "Albert Weinert");
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        private IEnumerable<PropertyInfo> GetPropertiesToActivate(Type type)
        {

            return type.GetProperties().Where(s => s.Name == "FullName" && s.PropertyType == typeof(string));
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Formatting;
using Umbraco.Cms.Core.Trees;

namespace UmbracoProject1.Controllers.Tree
{
    public class ReviewTreeController : Controller
    {
        protected override TreeNodeCollection GetTreeNodes(string id, FormDataCollection queryStrings)
        {
            // Implement the logic to retrieve data from your database tables and populate the tree nodes.
            TreeNodeCollection nodes = new TreeNodeCollection();

            // Add nodes for each record in your database table.
            // You can customize the structure and properties of each node as needed.

            return nodes;
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}

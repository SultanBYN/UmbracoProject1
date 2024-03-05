using Microsoft.AspNetCore.Components;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Services;
using UmbracoProject1.Controllers.Tree;

namespace UmbracoProject1.Interfaces
{
    public class ReviewTreeComponent : IComponent, ITreeService // Implement the ITreeService interface
    {
        private readonly ITreeService _treeService;

        public ReviewTreeComponent(ITreeService treeService)
        {
            _treeService = treeService;
        }

        public void Initialize()
        {
            // Assuming that _treeService.TreeControllerResolver is an instance of TreeControllerResolver
            _treeService.TreeControllerResolver.AddTreeController<ReviewTreeController>("reviewSection", "reviewTree");
        }

        public void Terminate()
        {
            // You can add termination logic here if needed
        }

        // Implement the TreeControllerResolver method from the ITreeService interface
        public void TreeControllerResolver()
        {
            // Implement the method here
        }
    }
}

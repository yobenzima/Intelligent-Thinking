using AuditNow.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/questioncategory")]
    [ApiController]
    public class QuestionCategoryController : ApiController
    {
        #region Fields
        private readonly IEntityService<QuestionCategory> mQuestionCategoriesService;
        private readonly ILogger<QuestionCategoryController> mLogger;
        #endregion

        #region Ctr
        public QuestionCategoryController(IEntityService<QuestionCategory> questionCategoriesService, ILogger<QuestionCategoryController> logger)
        {
            mQuestionCategoriesService = questionCategoriesService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllQuestionCategories")]
        public IActionResult GetAllQuestionCategories()
        {
            var tQuestionCategories = mQuestionCategoriesService.GetAll();
            return Ok(tQuestionCategories);
        }

        [HttpGet("GetAllQuestionCategoriesAsync")]
        public async Task<IActionResult> GetAllQuestionCategoriesAsync()
        {
            var tQuestionCategories = await mQuestionCategoriesService.GetAllAsync();
            return Ok(tQuestionCategories);
        }

        [HttpGet("GetQuestionCategoryById")]
        public IActionResult GetQuestionCategoryById(int id)
        {
            var tQuestionCategory = mQuestionCategoriesService.GetById(id);
            return Ok(tQuestionCategory);
        }

        [HttpGet("GetQuestionCategoryByIdAsync")]
        public async Task<IActionResult> GetQuestionCategoryByIdAsync(int id)
        {
            var tQuestionCategory = await mQuestionCategoriesService.GetByIdAsync(id);
            return Ok(tQuestionCategory);
        }
        #endregion
    }
}

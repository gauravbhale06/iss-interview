using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests
{
    public class TodoServiceTests
    {
        [Fact]
        public void Create_Adds_New_Item()
        {
            var service = new TodoService();

            var item = service.Create("test");

            Assert.Equal(1, item.Id);
            Assert.False(item.IsCompleted);
        }

        [Fact]
        public void Update_Invalid_Id_Returns_False()
        {
            var service = new TodoService();

            var result = service.Update(99, "x", true);

            Assert.False(result);
        }

        [Fact]
        public void Delete_Removes_Item()
        {
            var service = new TodoService();
            var item = service.Create("test");

            var deleted = service.Delete(item.Id);

            Assert.True(deleted);
            Assert.Empty(service.GetAll());
        }
    }
}

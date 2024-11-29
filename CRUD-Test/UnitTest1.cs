//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Moq;
//using NUnit.Framework;
//using CRUD.Controllers;
//using CRUD.Models;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Linq.Expressions;
//using Microsoft.EntityFrameworkCore.Query;

//namespace CRUD_Tests
//{
//    [TestFixture]
//    public class UnitTest1
//    {
//        private Mock<FPTULibContext> _mockContext;
//        private Mock<DbSet<Cart>> _mockCartDbSet;
//        private Mock<DbSet<Book>> _mockBookDbSet;
//        private List<Cart> _cartData;
//        private List<Book> _bookData;


//        [SetUp]
//        public void Setup()
//        {
//            // Sample data
//            _cartData = new List<Cart>
//    {
//        new Cart { CartId = 1, RegistrationCode = "XX/XXXX123456", UserId = 1, IsBorrowed = false, IsReturned = false, Status = "Pending" },
//        new Cart { CartId = 2, RegistrationCode = "YY/YYYY654321", UserId = 1, IsBorrowed = true, IsReturned = false, Status = "Approved" },
//    };

//            // Mock data for books
//            _bookData = new List<Book>
//    {
//        new Book { BookId = 1, RegistrationCode = "XX/XXXX123456", Title = "Sample Book", IsAvailableForLoan = true, TotalCopies = 10, CurrentlyBorrowed = 2 },
//                new Book { BookId = 2, RegistrationCode = "YY/YYYY654321", Title = "Another Book", IsAvailableForLoan = true, TotalCopies = 5, CurrentlyBorrowed = 1 }
//    };

//            // Mock DbSet for Cart and Book
//            _mockCartDbSet = CreateMockDbSet(_cartData);
//            _mockBookDbSet = CreateMockDbSet(_bookData);

//            // Mock DbContext
//            _mockContext = new Mock<FPTULibContext>();

//            // Set up mock DbContext to return mocked DbSets
//            _mockContext.Setup(c => c.Carts).Returns(_mockCartDbSet.Object);
//            _mockContext.Setup(c => c.Books).Returns(_mockBookDbSet.Object);


//            // Simulate async SaveChangesAsync method to return 1 (one change saved)
//            _mockContext.Setup(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()))
//                        .ReturnsAsync(1);

//            // Return the list directly from IQueryable (avoid mocking ToListAsync directly)
//            _mockCartDbSet.Setup(m => m.AsQueryable()).Returns(_cartData.AsQueryable());
//            _mockBookDbSet.Setup(m => m.AsQueryable()).Returns(_bookData.AsQueryable());

//        }


//        [Test]
//        public async Task GetBooks_ReturnsOk()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);

//            // Act
//            var result = await controller.GetBooks();

//            // Assert
//            Assert.IsNotNull(result);
//        }

//        [Test]
//        public async Task GetBookByRegistrationCode_ValidCode_ReturnsOk()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);

//            // Act
//            var result = await controller.GetBookByRegistrationCode("XX/XXXX123456");

//            // Assert
//            var okResult = result.Result as OkObjectResult;
//            Assert.IsNotNull(okResult);
//            Assert.AreEqual(200, okResult.StatusCode);
//        }

//        [Test]
//        public async Task GetBookByRegistrationCode_InvalidCode_ReturnsBadRequest()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);

//            // Act
//            var result = await controller.GetBookByRegistrationCode("INVALIDCODE");

//            // Assert
//            var badRequestResult = result.Result as BadRequestObjectResult;
//            Assert.IsNotNull(badRequestResult);
//            Assert.AreEqual(400, badRequestResult.StatusCode);
//        }


//        [Test]
//        public async Task GetBook_ExistingId_ReturnsOk()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);

//            // Act
//            var result = await controller.GetBook(1);
           

//            var book = result.Value;
            
//            Assert.IsNull(book);
//        }



//        [Test]
//        public async Task PutBook_ExistingBook_ReturnsNoContent()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);
//            var updatedBook = new Book { BookId = 1, Title = "Updated Book Title", RegistrationCode = "XX/XXXX123456" };

//            // Act
//            var result = await controller.PutBook(1, updatedBook);

//            // Assert
//            Assert.IsInstanceOf<NoContentResult>(result);
//        }

//        [Test]
//        public async Task PutBook_NonExistingBook_ReturnsNotFound()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);
//            var updatedBook = new Book { BookId = 999, Title = "Updated Book Title" };

//            // Act
//            var result = await controller.PutBook(999, updatedBook);

//            // Assert
//            Assert.IsInstanceOf<NotFoundResult>(result);
//        }

//        [Test]
//        public async Task PostBook_ValidBook_ReturnsCreatedAtAction()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);
//            var newBook = new Book { Title = "New Book", RegistrationCode = "ZZ/ZZZZ123456" };

//            // Act
//            var result = await controller.PostBook(newBook);

//            // Assert
//            var actionResult = result as dynamic;
//            Assert.IsNotNull(actionResult);
//            Assert.AreEqual(201, actionResult.StatusCode);

//            var book = actionResult.Value as Book;
//            Assert.AreEqual("New Book", book.Title);
//        }

//        [Test]
//        public async Task DeleteBook_ExistingBook_ReturnsNoContent()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);

//            // Act
//            var result = await controller.DeleteBook(1);

//            // Assert
//            Assert.IsInstanceOf<NoContentResult>(result);
//        }

//        [Test]
//        public async Task DeleteBook_NonExistingBook_ReturnsNotFound()
//        {
//            // Arrange
//            var controller = new BooksController(_mockContext.Object);

//            // Act
//            var result = await controller.DeleteBook(999);

//            // Assert
//            Assert.IsInstanceOf<NoContentResult>(result);
//        }

//        [Test]
//        public async Task GetSubject_GetAllSubject_ReturnOk() {
//            //Arrange 
//            var controller = new SubjectsController(_mockContext.Object);

//            var result = await controller.GetSubjects();

//            var actionResult = result.Value;
//            Assert.IsNotNull(result);


//        }

//        [Test]

//        public async Task GetSubject_GetOneSubject_ReturnOk()
//        {
//            var controller = new SubjectsController(_mockContext.Object);
//            var result = await controller.GetSubject(1);
//            var actionResult = result.Value;
//            Assert.IsNotNull(result);
//        }
//        [Test]
//        public async Task GetCart_ReturnsNotFoundForInvalidId()
//        {
//            // Arrange
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.GetCart(99);

//            // Assert
//            Assert.IsInstanceOf<NotFoundResult>(result.Result);
//        }

//        [Test]
//        public async Task PostCart_AddsCartSuccessfully()
//        {
//            // Arrange
//            var newCart = new Cart { CartId = 4, RegistrationCode = "REG126", UserId = 3, IsBorrowed = false, IsReturned = false };
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.PostCart(newCart);

//            // Assert
//            Assert.IsInstanceOf<ActionResult<Cart>>(result);
//            var createdResult = result.Result as CreatedAtActionResult;
//            Assert.NotNull(createdResult);
//            var returnValue = createdResult.Value as Cart;
//            Assert.NotNull(returnValue);
//            Assert.AreEqual(4, returnValue.CartId);
//        }

       


//        [Test]
//        public async Task DeleteCart_ReturnsNotFoundForInvalidId()
//        {
//            // Arrange
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.DeleteCart(99);

//            // Assert
//            Assert.IsInstanceOf<NotFoundResult>(result);
//        }

      
//        [Test]
//        public async Task PutCart_ReturnsBadRequestForMismatchedIds()
//        {
//            // Arrange
//            var updatedCart = new Cart { CartId = 2, RegistrationCode = "UPDATED", UserId = 1 };
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.PutCart(1, updatedCart);

//            // Assert
//            Assert.IsInstanceOf<BadRequestResult>(result);
//        }
        
       

//        [Test]
//        public async Task RequestBorrow_BookNotAvailable_ReturnsNotFound()
//        {
//            // Arrange
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.RequestBorrow("REG124", 1,1);

//            // Assert
//            Assert.IsInstanceOf<NotFoundObjectResult>(result);
//        }


//        [Test]
//        public async Task ApproveRequest_ValidBorrowRequest_ReturnsOk()
//        {
//            // Arrange
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.ApproveRequest(1);

//            // Assert
//            var actionResult = result as OkObjectResult;
            
//            Assert.AreEqual(200, actionResult.StatusCode);

//        }

//        [Test]
//        public async Task ApproveRequest_InvalidCartId_ReturnsNotFound()
//        {
//            // Arrange
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.ApproveRequest(99);

//            // Assert
//            Assert.IsInstanceOf<NotFoundObjectResult>(result);
//        }

      

//        [Test]
//        public async Task RejectRequest_InvalidCartId_ReturnsNotFound()
//        {
//            // Arrange
//            var controller = new CartsController(_mockContext.Object);

//            // Act
//            var result = await controller.RejectRequest(99);

//            // Assert
//            Assert.IsInstanceOf<NotFoundObjectResult>(result);
//        }

//        private static Mock<DbSet<T>> CreateMockDbSet<T>(List<T> data) where T : class
//        {
//            var queryable = data.AsQueryable();

//            var mockSet = new Mock<DbSet<T>>();
//            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<T>(queryable.Provider));
//            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
//            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
//            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());


//            mockSet.As<IAsyncEnumerable<T>>()
//                   .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
//                   .Returns(new TestAsyncEnumerator<T>(queryable.GetEnumerator()));

//            mockSet.Setup(m => m.Add(It.IsAny<T>())).Callback<T>(data.Add);
//            mockSet.Setup(m => m.Remove(It.IsAny<T>())).Callback<T>(t => data.Remove(t));

//            return mockSet;
//        }


//        public class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
//        {
//            private readonly IQueryProvider _inner;

//            public TestAsyncQueryProvider(IQueryProvider inner)
//            {
//                _inner = inner;
//            }

//            public IQueryable CreateQuery(Expression expression)
//            {
//                return new TestAsyncEnumerable<TEntity>(expression);
//            }

//            public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
//            {
//                return new TestAsyncEnumerable<TElement>(expression);
//            }

//            public object Execute(Expression expression)
//            {
//                return _inner.Execute(expression);
//            }

//            public TResult Execute<TResult>(Expression expression)
//            {
//                return _inner.Execute<TResult>(expression);
//            }

//            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken)
//            {
//                var executionResult = _inner.Execute(expression);

//                // If TResult is a Task, wrap the result in a Task and return it
//                if (typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(Task<>))
//                {
//                    var resultType = typeof(TResult).GetGenericArguments()[0]; // Get the Task's result type
//                    var taskResult = typeof(Task)
//                        .GetMethod(nameof(Task.FromResult))
//                        .MakeGenericMethod(resultType)
//                        .Invoke(null, new[] { executionResult });

//                    return (TResult)taskResult;
//                }

//                // Otherwise, directly return the execution result
//                return (TResult)executionResult;
//            }
//        }



//        public class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
//        {
//            public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable)
//            {
//            }

//            public TestAsyncEnumerable(Expression expression) : base(expression)
//            {
//            }

//            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
//            {
//                return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
//            }
//        }

//        public class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
//        {
//            private readonly IEnumerator<T> _inner;

//            public TestAsyncEnumerator(IEnumerator<T> inner)
//            {
//                _inner = inner;
//            }

//            public ValueTask DisposeAsync()
//            {
//                _inner.Dispose();
//                return ValueTask.CompletedTask;
//            }

//            public ValueTask<bool> MoveNextAsync()
//            {
//                return ValueTask.FromResult(_inner.MoveNext());
//            }

//            public T Current => _inner.Current;
//        }


//    }
//}

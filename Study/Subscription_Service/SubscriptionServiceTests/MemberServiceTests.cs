using Moq;
using Subscription_Service.Models;
using Subscription_Service.Services;
using Subscription_Service.Services.Interfaces;

namespace SubscriptionServiceTests
{
    public class MemberServiceTests
    {
        private readonly Mock<IMemberRepository> _repo = new();

        /// <summary>
        /// Тест перевіряє, що метод GetMember повертає правильний об'єкт Member для існуючого ID.
        /// Використовує Assert.Equal для перевірки точного значення.
        /// </summary>
        [Fact]
        public void GetMember_WithValidId_ReturnsCorrectMember()
        {
            // Arrange
            var expectedMember = new Member { Id = 1, Name = "John Doe", IsActive = true };
            _repo.Setup(r => r.GetById(1)).Returns(expectedMember);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.GetMember(1);

            // Assert
            Assert.Equal(expectedMember.Id, result?.Id);
            Assert.Equal(expectedMember.Name, result?.Name);
        }

        /// <summary>
        /// Тест перевіряє, що метод GetMember повертає null для неіснуючого ID.
        /// Використовує Assert.Null для перевірки на null.
        /// </summary>
        [Fact]
        public void GetMember_WithInvalidId_ReturnsNull()
        {
            // Arrange
            _repo.Setup(r => r.GetById(999)).Returns((Member?)null);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.GetMember(999);

            // Assert
            Assert.Null(result);
        }

        /// <summary>
        /// Тест перевіряє, що метод GetMember повертає не null для існуючого користувача.
        /// Використовує Assert.NotNull для перевірки на наявність об'єкта.
        /// </summary>
        [Fact]
        public void GetMember_WithExistingMember_ReturnsNotNull()
        {
            // Arrange
            var member = new Member { Id = 2, Name = "Jane Smith", IsActive = false };
            _repo.Setup(r => r.GetById(2)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.GetMember(2);

            // Assert
            Assert.NotNull(result);
        }

        /// <summary>
        /// Параметризований тест для перевірки методу IsActive з різними наборами даних.
        /// Використовує [Theory] та [InlineData] для тестування різних сценаріїв.
        /// </summary>
        [Theory]
        [InlineData(1, true, true)]
        [InlineData(2, false, false)]
        [InlineData(3, true, true)]
        [InlineData(4, false, false)]
        public void IsActive_WithDifferentMembers_ReturnsCorrectStatus(int memberId, bool isActive, bool expected)
        {
            // Arrange
            var member = new Member { Id = memberId, IsActive = isActive };
            _repo.Setup(r => r.GetById(memberId)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.IsActive(memberId);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Тест перевіряє, що метод IsActive повертає true для активного користувача.
        /// Використовує Assert.True для булевої перевірки.
        /// </summary>
        [Fact]
        public void IsActive_WithActiveMember_ReturnsTrue()
        {
            // Arrange
            var member = new Member { Id = 1, IsActive = true };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.IsActive(1);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Тест перевіряє, що метод IsActive повертає false для неактивного користувача.
        /// Використовує Assert.False для протилежної булевої перевірки.
        /// </summary>
        [Fact]
        public void IsActive_WithInactiveMember_ReturnsFalse()
        {
            // Arrange
            var member = new Member { Id = 1, IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.IsActive(1);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Тест перевіряє, що метод IsActive повертає false для неіснуючого користувача.
        /// Використовує Assert.False та перевірку, що результат не дорівнює true.
        /// </summary>
        [Fact]
        public void IsActive_WithNonExistentMember_ReturnsFalse()
        {
            // Arrange
            _repo.Setup(r => r.GetById(999)).Returns((Member?)null);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.IsActive(999);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Тест перевіряє, що метод GetMember викликає репозиторій з правильним ID.
        /// Використовує Verify для перевірки виклику методу мок-об'єкта.
        /// </summary>
        [Fact]
        public void GetMember_CallsRepositoryWithCorrectId()
        {
            // Arrange
            var member = new Member { Id = 5, Name = "Test User" };
            _repo.Setup(r => r.GetById(5)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            service.GetMember(5);

            // Assert
            _repo.Verify(r => r.GetById(5), Times.Once);
        }

        /// <summary>
        /// Тест перевіряє, що метод IsActive викликає репозиторій рівно один раз.
        /// Використовує Verify з Times.Exactly для перевірки кількості викликів.
        /// </summary>
        [Fact]
        public void IsActive_CallsRepositoryExactlyOnce()
        {
            // Arrange
            var member = new Member { Id = 1, IsActive = true };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            service.IsActive(1);

            // Assert
            _repo.Verify(r => r.GetById(1), Times.Exactly(1));
        }

        /// <summary>
        /// Тест перевіряє, що метод IsActive викликає репозиторій хоча б один раз.
        /// Використовує Verify з Times.AtLeastOnce для гнучкої перевірки викликів.
        /// </summary>
        [Fact]
        public void IsActive_CallsRepositoryAtLeastOnce()
        {
            // Arrange
            var member = new Member { Id = 1, IsActive = true };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            service.IsActive(1);

            // Assert
            _repo.Verify(r => r.GetById(1), Times.AtLeastOnce);
        }

        /// <summary>
        /// Тест перевіряє, що метод GetMember не викликає Update метод репозиторію.
        /// Використовує Verify з Times.Never для переконання, що метод не викликано.
        /// </summary>
        [Fact]
        public void GetMember_DoesNotCallUpdate()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "Test" };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            service.GetMember(1);

            // Assert
            _repo.Verify(r => r.Update(It.IsAny<Member>()), Times.Never);
        }

        /// <summary>
        /// Тест перевіряє, що метод GetMember приймає будь-яке значення ID.
        /// Використовує It.IsAny для перевірки аргументу.
        /// </summary>
        [Fact]
        public void GetMember_AcceptsAnyId()
        {
            // Arrange
            var member = new Member { Id = 100, Name = "Any User" };
            _repo.Setup(r => r.GetById(It.IsAny<int>())).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.GetMember(100);

            // Assert
            Assert.NotNull(result);
            _repo.Verify(r => r.GetById(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Тест перевіряє, що метод GetMember викликається з правильним предикатом.
        /// Використовує It.Is з предикатом для перевірки аргументу.
        /// </summary>
        [Fact]
        public void GetMember_WithPredicateCheck_CallsRepositoryCorrectly()
        {
            // Arrange
            var member = new Member { Id = 10, Name = "Predicate Test" };
            _repo.Setup(r => r.GetById(It.Is<int>(id => id > 0 && id < 100))).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            var result = service.GetMember(10);

            // Assert
            Assert.NotNull(result);
            _repo.Verify(r => r.GetById(It.Is<int>(id => id > 0 && id < 100)), Times.Once);
        }

        /// <summary>
        /// Тест перевіряє, що метод GetMember повертає об'єкт, який не дорівнює іншому об'єкту.
        /// Використовує Assert.NotEqual для переконання, що значення відрізняється.
        /// </summary>
        [Fact]
        public void GetMember_ReturnsDifferentMember_NotEqual()
        {
            // Arrange
            var member1 = new Member { Id = 1, Name = "John Doe", IsActive = true };
            var member2 = new Member { Id = 2, Name = "Jane Smith", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member1);
            _repo.Setup(r => r.GetById(2)).Returns(member2);
            var service = new MemberService(_repo.Object);

            // Act
            var result1 = service.GetMember(1);
            var result2 = service.GetMember(2);

            // Assert
            Assert.NotEqual(result1?.Id, result2?.Id);
            Assert.NotEqual(result1?.Name, result2?.Name);
        }

        /// <summary>
        /// Тест перевіряє, що метод IsActive викликається не більше одного разу.
        /// Використовує Verify з Times.AtMost для гнучкої перевірки викликів.
        /// </summary>
        [Fact]
        public void IsActive_CallsRepositoryAtMostOnce()
        {
            // Arrange
            var member = new Member { Id = 1, IsActive = true };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            var service = new MemberService(_repo.Object);

            // Act
            service.IsActive(1);

            // Assert
            _repo.Verify(r => r.GetById(1), Times.AtMost(1));
        }
    }
}

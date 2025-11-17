using Moq;
using Subscription_Service.Models;
using Subscription_Service.Services;
using Subscription_Service.Services.Interfaces;

namespace SubscriptionServiceTests
{
    public class SubscriptionServiceTests
    {
        private readonly Mock<IMemberRepository> _repo = new();
        private readonly Mock<IPaymentService> _payment = new();
        private readonly Mock<INotificationService> _notify = new();

        /// <summary>
        /// Тест перевіряє успішне поновлення підписки з валідними даними.
        /// Використовує Assert.True для перевірки успішного результату.
        /// </summary>
        [Fact]
        public void RenewSubscription_WithValidData_ReturnsTrue()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            var result = service.RenewSubscription(1, 100m, 30);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription викидає виняток для неіснуючого користувача.
        /// Використовує Assert.Throws для перевірки винятків.
        /// </summary>
        [Fact]
        public void RenewSubscription_WithNonExistentMember_ThrowsArgumentException()
        {
            // Arrange
            _repo.Setup(r => r.GetById(999)).Returns((Member?)null);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => 
                service.RenewSubscription(999, 100m, 30));
            Assert.Equal("Member not found", exception.Message);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription повертає false при невдалій перевірці платежу.
        /// Використовує Assert.False для протилежної булевої перевірки.
        /// </summary>
        [Fact]
        public void RenewSubscription_WithFailedPayment_ReturnsFalse()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(false);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            var result = service.RenewSubscription(1, 100m, 30);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Параметризований тест для перевірки поновлення підписки з різними сумами та кількістю днів.
        /// Використовує [Theory] та [InlineData] для тестування різних наборів даних.
        /// </summary>
        [Theory]
        [InlineData(1, 50.0, 15, true)]
        [InlineData(2, 100.0, 30, true)]
        [InlineData(3, 200.0, 60, true)]
        [InlineData(4, 300.0, 90, true)]
        public void RenewSubscription_WithDifferentAmountsAndDays_ReturnsTrue(
            int memberId, double amountDouble, int days, bool expected)
        {
            // Arrange
            decimal amount = (decimal)amountDouble;
            var member = new Member { Id = memberId, Name = $"User{memberId}", IsActive = false };
            _repo.Setup(r => r.GetById(memberId)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(memberId, amount)).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            var result = service.RenewSubscription(memberId, amount, days);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription викликає Update репозиторію після успішного платежу.
        /// Використовує Verify для перевірки виклику методу мок-об'єкта.
        /// </summary>
        [Fact]
        public void RenewSubscription_WithSuccessfulPayment_CallsRepositoryUpdate()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.RenewSubscription(1, 100m, 30);

            // Assert
            _repo.Verify(r => r.Update(It.IsAny<Member>()), Times.Once);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription не викликає Update при невдалій перевірці платежу.
        /// Використовує Verify з Times.Never для переконання, що метод не викликано.
        /// </summary>
        [Fact]
        public void RenewSubscription_WithFailedPayment_DoesNotCallUpdate()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(false);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.RenewSubscription(1, 100m, 30);

            // Assert
            _repo.Verify(r => r.Update(It.IsAny<Member>()), Times.Never);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription викликає SendNotification рівно один раз.
        /// Використовує Verify з Times.Exactly для перевірки кількості викликів.
        /// </summary>
        [Fact]
        public void RenewSubscription_WithSuccessfulPayment_SendsNotificationExactlyOnce()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.RenewSubscription(1, 100m, 30);

            // Assert
            _notify.Verify(n => n.SendNotification("Subscription renewed!", 1), Times.Exactly(1));
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription викликає SendNotification хоча б один раз.
        /// Використовує Verify з Times.AtLeastOnce для гнучкої перевірки викликів.
        /// </summary>
        [Fact]
        public void RenewSubscription_WithSuccessfulPayment_SendsNotificationAtLeastOnce()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.RenewSubscription(1, 100m, 30);

            // Assert
            _notify.Verify(n => n.SendNotification(It.IsAny<string>(), It.IsAny<int>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription викликає VerifyPayment з правильними параметрами.
        /// Використовує It.Is з предикатом для перевірки аргументу.
        /// </summary>
        [Fact]
        public void RenewSubscription_CallsVerifyPaymentWithCorrectParameters()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(
                It.Is<int>(id => id == 1), 
                It.Is<decimal>(amount => amount > 0 && amount <= 1000)))
                .Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.RenewSubscription(1, 100m, 30);

            // Assert
            _payment.Verify(p => p.VerifyPayment(
                It.Is<int>(id => id == 1), 
                It.Is<decimal>(amount => amount > 0 && amount <= 1000)), Times.Once);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription приймає будь-яке значення для paymentAmount.
        /// Використовує It.IsAny для перевірки аргументу.
        /// </summary>
        [Fact]
        public void RenewSubscription_AcceptsAnyPaymentAmount()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(It.IsAny<int>(), It.IsAny<decimal>())).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            var result = service.RenewSubscription(1, 500m, 30);

            // Assert
            Assert.True(result);
            _payment.Verify(p => p.VerifyPayment(It.IsAny<int>(), It.IsAny<decimal>()), Times.Once);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription встановлює правильну дату закінчення підписки.
        /// Використовує Assert.Equal для перевірки точного значення дати.
        /// </summary>
        [Fact]
        public void RenewSubscription_SetsCorrectSubscriptionEndDate()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);
            var expectedDate = DateTime.Now.AddDays(30);

            // Act
            service.RenewSubscription(1, 100m, 30);

            // Assert
            Assert.NotNull(member.SubscriptionEnd);
            Assert.True(member.SubscriptionEnd.Value.Date >= expectedDate.Date);
        }

        /// <summary>
        /// Тест перевіряє, що метод RenewSubscription встановлює IsActive в true після успішного поновлення.
        /// Використовує Assert.True для перевірки булевого значення.
        /// </summary>
        [Fact]
        public void RenewSubscription_SetsIsActiveToTrue()
        {
            // Arrange
            var member = new Member { Id = 1, Name = "John", IsActive = false };
            _repo.Setup(r => r.GetById(1)).Returns(member);
            _payment.Setup(p => p.VerifyPayment(1, 100m)).Returns(true);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.RenewSubscription(1, 100m, 30);

            // Assert
            Assert.True(member.IsActive);
        }

        /// <summary>
        /// Тест перевіряє, що метод DeactivateExpiredMembers деактивує всіх користувачів з простроченою підпискою.
        /// Використовує Assert.False для перевірки деактивації.
        /// </summary>
        [Fact]
        public void DeactivateExpiredMembers_DeactivatesExpiredMembers()
        {
            // Arrange
            var expiredMember1 = new Member { Id = 1, Name = "Expired1", IsActive = true, SubscriptionEnd = DateTime.Now.AddDays(-5) };
            var expiredMember2 = new Member { Id = 2, Name = "Expired2", IsActive = true, SubscriptionEnd = DateTime.Now.AddDays(-10) };
            var activeMember = new Member { Id = 3, Name = "Active", IsActive = true, SubscriptionEnd = DateTime.Now.AddDays(10) };
            
            var members = new List<Member> { expiredMember1, expiredMember2, activeMember };
            _repo.Setup(r => r.GetAll()).Returns(members);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.DeactivateExpiredMembers();

            // Assert
            Assert.False(expiredMember1.IsActive);
            Assert.False(expiredMember2.IsActive);
            Assert.True(activeMember.IsActive);
        }

        /// <summary>
        /// Тест перевіряє, що метод DeactivateExpiredMembers викликає Update для кожного простроченого користувача.
        /// Використовує Verify з Times.Exactly для перевірки кількості викликів.
        /// </summary>
        [Fact]
        public void DeactivateExpiredMembers_CallsUpdateForEachExpiredMember()
        {
            // Arrange
            var expiredMember1 = new Member { Id = 1, Name = "Expired1", IsActive = true, SubscriptionEnd = DateTime.Now.AddDays(-5) };
            var expiredMember2 = new Member { Id = 2, Name = "Expired2", IsActive = true, SubscriptionEnd = DateTime.Now.AddDays(-10) };
            var members = new List<Member> { expiredMember1, expiredMember2 };
            _repo.Setup(r => r.GetAll()).Returns(members);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.DeactivateExpiredMembers();

            // Assert
            _repo.Verify(r => r.Update(It.IsAny<Member>()), Times.Exactly(2));
        }

        /// <summary>
        /// Тест перевіряє, що метод DeactivateExpiredMembers викликає SendNotification для кожного простроченого користувача.
        /// Використовує Verify з Times.AtLeastOnce для гнучкої перевірки викликів.
        /// </summary>
        [Fact]
        public void DeactivateExpiredMembers_SendsNotificationForExpiredMembers()
        {
            // Arrange
            var expiredMember = new Member { Id = 1, Name = "Expired", IsActive = true, SubscriptionEnd = DateTime.Now.AddDays(-5) };
            var members = new List<Member> { expiredMember };
            _repo.Setup(r => r.GetAll()).Returns(members);
            var service = new SubscriptionService(_repo.Object, _payment.Object, _notify.Object);

            // Act
            service.DeactivateExpiredMembers();

            // Assert
            _notify.Verify(n => n.SendNotification("Membership expired", It.IsAny<int>()), Times.AtLeastOnce);
        }
    }
}

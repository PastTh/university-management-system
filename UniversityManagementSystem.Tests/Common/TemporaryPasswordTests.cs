using UniversityManagementSystem.Application.Common;
using Xunit;

namespace UniversityManagementSystem.Tests.Common
{
    public class TemporaryPasswordTests
    {
        [Fact]
        public void Generate_MeetsThePasswordRules()
        {
            for (var i = 0; i < 200; i++)
            {
                var password = TemporaryPassword.Generate();

                Assert.True(password.Length >= 12);
                Assert.True(password.Any(char.IsUpper));
                Assert.True(password.Any(char.IsLower));
                Assert.True(password.Any(char.IsDigit));
                Assert.True(password.Any(c => !char.IsLetterOrDigit(c)));
            }
        }

        [Fact]
        public void Generate_ReturnsADifferentPasswordEachTime()
        {
            var passwords = Enumerable.Range(0, 50)
                .Select(_ => TemporaryPassword.Generate())
                .ToHashSet();

            Assert.Equal(50, passwords.Count);
        }
    }
}
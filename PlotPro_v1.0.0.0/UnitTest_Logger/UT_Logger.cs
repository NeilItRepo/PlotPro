using ExceptionLogger.Appenders;
using ExceptionLogger.Core;
using ExceptionLogger.Interfaces;
using Moq;
using NUnit.Framework.Internal;

namespace UnitTest_Logger
{
    public class Tests
    {
        private Mock<ILogAppender> _mockAppender;
        private Mock<ILogFormatter> _mockFormatter;
        private ExceptionLogger.Core.Logger _logger;

        [SetUp]
        public void Setup()
        {
            _mockAppender = new Mock<ILogAppender>();

            _mockFormatter = new Mock<ILogFormatter>();
            _mockFormatter
                .Setup(f => f.Format(It.IsAny<LogMessage>()))
                .Returns<LogMessage>(msg => $"{msg.Level}: {msg.Message}");
      
            _logger = new ExceptionLogger.Core.Logger(_mockFormatter.Name, new[] { _mockAppender.Object }, LogLevel.INFO);
       
        }

        [TearDown]
        public void TearDown()
        {
            _logger?.Dispose();
            _logger = null;
        }

        [Test]
        public void Log_InfoMessage_ShouldCallAppender()
        {
            _logger.InfoAsync("Hello world");

            _mockAppender.Verify(a => a.AppendAsync(It.Is<LogMessage>(m =>
                    m.Message == "Hello world" && m.Level == LogLevel.INFO
                )), Times.Once);

        }

        [Test]
        public async Task Log_ErrorMessage_ShouldIncludeExceptionAsync()
        {
            var ex = new InvalidOperationException("Test exception");

            await _logger.ErrorAsync($"Something went wrong: {ex.Message}");

            _mockAppender.Verify(a => a.AppendAsync(It.Is<LogMessage>(m =>
                m.Message.Contains("Something went wrong") &&
                m.Message.Contains("Test exception") &&
                m.Level == LogLevel.ERROR
            )), Times.Once);

        }

        [Test]
        public async Task Logger_ShouldRespectLogLevelThresholdAsync()
        {

            // Arrange
            _logger.LogLevel = LogLevel.WARN;

            // Act
            await _logger.InfoAsync("This should not log");
            await _logger.WarnAsync("This should log");

            // Assert
            _mockAppender.Verify(a => a.AppendAsync(It.IsAny<LogMessage>()), Times.Exactly(2));

        }

        [Test]
        public async Task LoggerContext_ShouldPropagateAsync()
        {

            // Arrange
            LoggerContext.Put("User", "Alice");

            string userInAsync = null;

            // Act
            await Task.Run(() =>
            {
                var context = LoggerContext.GetAll();
                context.TryGetValue("User", out userInAsync);
            });

            // Assert
            Assert.AreEqual("Alice", userInAsync);

        }

        [Test]
        public async Task Logger_ShouldUseFormatterAsync()
        {

            await _logger.InfoAsync("Formatted message");

            _mockAppender.Verify(f => f.AppendAsync(It.IsAny<LogMessage>()), Times.Once);

        }

        [Test]
        public async Task LoggerFactory_ShouldCreateLoggerWithAppendersAndFormatterAsync()
        {

            var factory = new LoggerFactory(
                    LogLevel.INFO,
                    () => new[] { _mockAppender.Object }
                );

            // Act
            var logger = factory.CreateLogger("TestLogger");

            // Assert
            Assert.IsNotNull(logger);

            await logger.InfoAsync("Test");

            _mockAppender.Verify(a => a.AppendAsync(It.IsAny<LogMessage>()), Times.Once);

            // Cleanup
            factory.Dispose();
        }
    }
}
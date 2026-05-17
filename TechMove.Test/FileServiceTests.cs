using Microsoft.AspNetCore.Http;
using Moq;
using TechMove.Web.Services;

namespace TechMove.Tests
{
    public class FileServiceTests
    {
        private readonly FileService _service;

        public FileServiceTests()
        {
            var mockEnv = new Mock<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
            mockEnv.Setup(e => e.WebRootPath).Returns("wwwroot");
            _service = new FileService(mockEnv.Object);
        }

        private IFormFile CreateMockFile(string fileName, long size = 1024)
        {
            var mock = new Mock<IFormFile>();
            mock.Setup(f => f.FileName).Returns(fileName);
            mock.Setup(f => f.Length).Returns(size);
            return mock.Object;
        }

        [Fact]
        public void IsValidPdf_WithPdfFile_ReturnsTrue()
        {
            var file = CreateMockFile("agreement.pdf");
            Assert.True(_service.IsValidPdf(file));
        }

        [Fact]
        public void IsValidPdf_WithExeFile_ReturnsFalse()
        {
            var file = CreateMockFile("malware.exe");
            Assert.False(_service.IsValidPdf(file));
        }

        [Fact]
        public void IsValidPdf_WithDocxFile_ReturnsFalse()
        {
            var file = CreateMockFile("document.docx");
            Assert.False(_service.IsValidPdf(file));
        }

        [Fact]
        public void IsValidPdf_WithNullFile_ReturnsFalse()
        {
            Assert.False(_service.IsValidPdf(null!));
        }

        [Fact]
        public void IsValidPdf_WithEmptyFile_ReturnsFalse()
        {
            var file = CreateMockFile("empty.pdf", 0);
            Assert.False(_service.IsValidPdf(file));
        }
    }
}
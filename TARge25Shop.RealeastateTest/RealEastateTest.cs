using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using Xunit;


namespace TARge25Shop.RealeastateTest
{
    public class RealEastateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            //arrange
            RealEstateDto dto = new RealEstateDto()
            {
                Area = 120.5,
                Location = "Test loc",
                RoomNumber = 1,
                BuildingType = "House",
                Files = new List<IFormFile>(),
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task ShouldNot_GetRealEastateID_WhenIDNotEqual()
        {
            // ülesseade
            var wrongGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var goodGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            // tegevus
            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)goodGuid.Id);
            

            // kontroll
            Assert.NotNull(result);
            Assert.NotEqual(wrongGuid.Id, goodGuid.Id);
        }
        [Fact]
        public async Task Should_GetRealEastateByID_WhenGuidIsEqual()
        {
            // ülesseade
            //var wrongGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var goodGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            //goodGuid.Id = Guid.Parse("ecbc059a-0bca-4df2-aae9-a3211e69185a");

            // tegevus
            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)goodGuid.Id);


            // kontroll
            Assert.NotNull(goodGuid);
            Assert.Equal(result.Id, goodGuid.Id);
        }
        [Fact]
        public async Task Should_RealEastateDeletedByID_WhenReturnedResultIsEqual()
        {
            // ülesseade
            //var wrongGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var goodGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            //goodGuid.Id = Guid.Parse("ecbc059a-0bca-4df2-aae9-a3211e69185a");

            // tegevus
            var result = await Svc<IRealEstateServices>().Delete((Guid)goodGuid.Id);
            var afterresult = await Svc<IRealEstateServices>().DetailAsync((Guid)goodGuid.Id);


            // kontroll
            //Assert.Null(goodGuid);
            Assert.Equal(result.Id, goodGuid.Id);
            Assert.Null(afterresult);

        }
        [Fact]
        public async Task ShouldNot__RealEastateDeletedByID_WhenDidNotDelete()
        {
            // ülesseade
            var goodGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var wrongGuid = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            //goodGuid.Id = Guid.Parse("ecbc059a-0bca-4df2-aae9-a3211e69185a");

            // tegevus
            var result = await Svc<IRealEstateServices>().Delete((Guid)wrongGuid.Id);
            //var afterresult = await Svc<IRealEstateServices>().DetailAsync((Guid)goodGuid.Id);


            // kontroll
            //Assert.Null(afterresult);
            Assert.NotEqual(wrongGuid.Id, goodGuid.Id);
            Assert.NotNull(goodGuid);
        }
        [Fact]
        public async Task ShouldNot_CreateRealEstate_WhenZeroData()
        {
            // ülesseade
            RealEstateDto dto = MockRealEstateZeroData();

            // tegevus
            var result = await Svc<IRealEstateServices>().Create(dto);

            // kontroll
            Assert.NotNull(result);
            Assert.Equal(string.Empty, result.Location);
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataTypeIsValid()
        {
            // ülesseade
            RealEstateDto realEstate = new()
            {
                Area = 75.5,
                Location = "Tallinn, Kristiine",
                RoomNumber = 3,
                BuildingType = "Korter",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };

            // tegevus
            var result = await Svc<IRealEstateServices>().Create(realEstate);

            // isType kasutada RoomNumber, Location ja CreateAt
            // kontroll
            Assert.NotNull(result);
            Assert.IsType<int>(result.RoomNumber);
            Assert.IsType<string>(result.Location);
            Assert.NotNull(result.CreatedAt);
            Assert.IsType<DateTime>(result.CreatedAt);
        }
        [Fact]
        public async Task Should_DeleteRelatedImages_WhenDeleteRealEstate()
        {
            // Arrange (Ülesseade)
            RealEstateDto dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);

            // Loome mälus näidispildi (IFormFile), et RealEstateServices.Create salvestaks selle FileToDatabases tabelisse
            var db = Svc<TARge25ShopContext>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "kitchen.jpg",
                ImageData = new byte[] { 1, 2, 3 }
            });
            await db.SaveChangesAsync();

            await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            var leftovers = db.FileToDatabases.Where(x=> x.RealEstateId == (Guid)created.Id).ToList();

            //Assert.Null(deletedRealEstate);
            Assert.Empty(leftovers);
        }
        [Theory]
        [InlineData(55.3, 2, "Tallinn", "Appartment")]
        [InlineData(120.0, 4, "Tartu", "House")]
        public async Task Should_CreateRealEstate_WithProvidevalues(double area, int roomNumber, string location, string buildingType)
        {
            //arrange
            var dto = new RealEstateDto
            {
                Area = area,
                RoomNumber = roomNumber,
                Location = location,
                BuildingType = buildingType
            };

            //act

            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);
            Assert.Equal(area, result.Area);
            Assert.Equal(roomNumber, result.RoomNumber);
            Assert.Equal(location, result.Location);
            Assert.Equal(buildingType, result.BuildingType);


        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Should_ReturnRealEstate_WhenSearchById(bool shouldExist)
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();
            Guid searchId;

            if (shouldExist)
            {
                var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);
                searchId = (Guid)createdRealEstate.Id;
            }
            else
            {
                searchId = Guid.NewGuid();
            }

            // Act
            var result = await Svc<IRealEstateServices>().DetailAsync(searchId);

            // Assert
            if (shouldExist)
            {
                Assert.NotNull(result);
                Assert.Equal(searchId, result.Id);
                Assert.Equal(dto.Location, result.Location);
                Assert.Equal(dto.Area, result.Area);
                Assert.Equal(dto.RoomNumber, result.RoomNumber);
                Assert.Equal(dto.BuildingType, result.BuildingType);
            }
            else
            {
                Assert.Null(result);
            }
        }


        /// <summary>
        /// Mock dates
        /// </summary>
        /// <returns></returns>
        private RealEstateDto MockRealEstateData()
        {

            return new RealEstateDto
            {
                Area = 120.5,
                Location = "Test loc",
                RoomNumber = 1,
                BuildingType = "House",
                Files = new List<IFormFile>(),
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };

        }
        private RealEstateDto MockRealEstateZeroData()
        {

            return new RealEstateDto
            {
                Area = 0.0,
                Location = "",
                RoomNumber = 0,
                BuildingType = "",
                CreatedAt = null,
                ModifiedAt = null,
            };

}
    }
}

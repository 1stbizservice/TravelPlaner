
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.TourManagement;


[Collection(ApiCollection.Name)]
[Trait("Category", "TourWriteTest")]
public sealed class TourWriteTest(TestFactory app) : DbTestBase(app)
{
    //-------Create-----

    //Flow
    //1. Create tour with deleted / invalid group id get 403

    //2. Create tour with updated, deleted in Trips and Rooms change set get 400

    //3. Create tour with members not belong to scoped group or deleted get 403

    //4. Create tour exceed Group Owner tier limit on Tour/Trip/Room get 403

    //5. Create tour with name fileds (tour name, trip name, room name) exceed system limit get 400

    //6. Create tour with duplicates room assignment get 400

    //7. Non group owner nor primary create tour get 403

    //Security - N/A

    //Race condition - N/A


}
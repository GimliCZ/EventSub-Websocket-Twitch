using Newtonsoft.Json;
using Twitch.EventSub.API.Models;

namespace TwitchEventSub_Websocket.Tests.TwitchApiTests
{
    public class ApiTests
    {
        public ApiTests()
        {
        }

        [Fact]
        public void TestRequestSerializationForSubscription()
        {
            // Arrange
            var request = new CreateSubscriptionRequest
            {
                Type = "user.update",
                Version = "1",
                Condition = new Condition { UserId = "1234" },
                Transport = new Transport { Method = "conduit", ConduitId = "bfcfc993-26b1-b876-44d9-afe75a379dac" }
            };

            var expectedRequestJson = @"{
            ""type"": ""user.update"",
            ""version"": ""1"",
            ""condition"": {
                ""user_id"": ""1234""
            },
            ""transport"": {
                ""method"": ""conduit"",
                ""conduit_id"": ""bfcfc993-26b1-b876-44d9-afe75a379dac""
            }
        }";

            expectedRequestJson = expectedRequestJson.Replace("\r", "").Replace("\n", "").Replace(" ", "");
            var serializedRequest = JsonConvert.SerializeObject(request);

            // Assert
            Assert.Equal(expectedRequestJson, serializedRequest);
        }

        [Fact]
        public void TestResponseDeserializationForConduitSubscription()
        {
            // Arrange
            var responseJson = @"{
            ""total"": 1,
            ""data"": [
                {
                    ""id"": ""26b1c993-bfcf-44d9-b876-379dacafe75a"",
                    ""status"": ""enabled"",
                    ""type"": ""user.update"",
                    ""version"": ""1"",
                    ""condition"": {
                        ""user_id"": ""1234""
                    },
                    ""created_at"": ""2020-11-10T14:32:18.730260295Z"",
                    ""transport"": {
                        ""method"": ""conduit"",
                        ""conduit_id"": ""bfcfc993-26b1-b876-44d9-afe75a379dac""
                    },
                    ""cost"": 1
                }
            ],
            ""total_cost"": 1,
            ""max_total_cost"": 10000,
            ""pagination"": {}
        }";

            var response = JsonConvert.DeserializeObject<GetSubscriptionsResponse>(responseJson);

            // Assert
            Assert.NotNull(response);
            var transport = response.Data.Single().Transport;
            Assert.Equal("conduit", transport.Method);
            Assert.Equal("bfcfc993-26b1-b876-44d9-afe75a379dac", transport.ConduitId);
        }
    }
}
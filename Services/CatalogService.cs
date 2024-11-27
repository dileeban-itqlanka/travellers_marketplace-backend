using ITQLankaAPI.Models;
using System.Text.Json;
using System.Text;
using Azure.Core;

namespace ITQLankaAPI.Services
{
    public class CatalogService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CatalogService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public object TransformPayload(object originalPayload)
        {
            dynamic payload = originalPayload;

            // Transforming the payload
            var transformedPayload = new
            {
                CatalogProductOfferingsQueryRequest = new
                {
                    CatalogProductOfferingsRequest = new
                    {
                        @type = "CatalogProductOfferingsRequestAir",
                        maxNumberOfUpsellsToReturn = 4,
                        contentSourceList = new[] { "GDS" },
                        PassengerCriteria = new[]
                        {
                    new
                    {
                        @type = "PassengerCriteria",
                        number = payload.passengers.adult + payload.passengers.child + payload.passengers.infant,
                        passengerTypeCode = "ADT"
                    }
                },
                        SearchCriteriaFlight = new[]
                        {
                    new
                    {
                        @type = "SearchCriteriaFlight",
                        departureDate = payload.departureDate, // Assuming it's already formatted as YYYY-MM-DD
                        From = new { value = payload.onewaydeparture },
                        To = new { value = payload.onewaydestination }
                    }
                },
                        SearchModifiersAir = new
                        {
                            @type = "SearchModifiersAir",
                            CarrierPreference = new[]
                            {
                        new
                        {
                            @type = "CarrierPreference",
                            preferenceType = "Preferred",
                            carriers = new[] { "AA" } // Static carrier example; adjust as needed
                        }
                    }
                        }
                    }
                }
            };

            return transformedPayload;
        }


        public async Task<string> SendCatalogSearchRequestAsync(OneWayFlightRequest request)
        {
            // Ensure decompression for response
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };

            // Set up HTTP client
            using var httpClient = new HttpClient(handler);

            // Add headers
            //httpClient.DefaultRequestHeaders.Authorization =
            //    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authorizationHeader.Replace("Bearer ", ""));
            httpClient.DefaultRequestHeaders.Authorization =
    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoiN3F0aXQxNDdiNHUzIn0..jF-dViZGSmwtDXNpwYz-Kg.6W22o6228R0FPLoCGA5GDfhhOb56DbjF28E4gf27rKbW0xVd8Pi9LVkITgYnlbHVY1I8-8jCqWhA6rcQr76IrNnLuFSTtR4p2gYjCFJ7Byyd0c0k2wWcp5BEgRgVSerbC_v4hLqgcjXm6cAQHskLjGvkfbYyLulk-mJ--_VP39Da_yCkw1B8m1Ga0kUmbVZtvu5eQO5PEVxwriXSSHtcim7Zfqiv4n_w-be2T9iFhbb_A9j1Lj700oYCWMMnnjrTYOl5V1ZSa0QwAo-4EBnAQnR4CiI3cjq_AUT4o7XGBGNSlq_JvCfgkCs7bmEttfITdfrqp97rVB-HMmlR-kNlcx5Zox7qlh4dA65iRjc_3xAoXR3i8K36ZNx0ykvPfyXxwYViaQDqVVJPEFg1rdWfKUz7yXfFwBWdKFYHhHtwf04h1FnqnNkzBfBXLfHPtxSZzu8GUZ5Do7O5BFlo6QylPvuXc4Nd3TksuMWgmdIcg2muvTn7Bwpiczj6iG4PHAzPc4Hxh-3NFpck2LVbfuVc3mnElAyV25SejMPSzgjKTXmycSIDs6C8IepbAtMiKbfiP8x8X3ZwqzToI5CWUUiFLBRqYsxOIYgacDEcL_qGGqTb6EArZbz7FjYzxrRXuxykeMgwtMSiRZ401CW2elqf_X2gh4s9M0L4sns0lxjt-r6oCxdzKpGeHTWBwb4o3-UTneEMLM27LiXGFdfQI1FIx1Qzmcg_fvqju_H-4ZTpB2AgeiqWMjdJZrba-1xECDgsqqAXGa_Zd6lwMta5r4pH77zEaN0emjB9IB7gjDvV1iAMLBnhg1qGzcvr0Cb-F4j9cKyjaCckb0KDw7W1j51zLV9-cV-elBVGdzPsUn0OTUryz9RtaIGnj1bZz0opHZcUSqyZg-JIMCdcCvJIcsRXGStQ-vBXOAd5KxUXQKU3FDO1OLy2ngomq67E8tYOYRR9xaEF9Uxpvj-5QXnp91LnUweQN5MdljK0y77SPqrrC2wM6ZoxSdaaeFkN2TivWrVuZPvqnHT8lmWLAZRPNTZZdFaDhWwk-ATvE4JCtj5921PgZPxL5K3Eua02rvDeQ6-ycGwEgdgPmKUX1wcxmMgbK3MIsRhNUAhgA0W5s0BjC2LLuQnOMSRk-2-nWZAz5thVB7mToWu95Ly8bWUGDfhbHSgY-5TmnZwmj9mt_2l-4g4-ks2dXntWGU5SV6ql6fPoUUyADsly2sMy04Apjer2uko1EUcAid7eG2VZPf-nQ4sF5o5h__J1DUggJQsjrmwp-jxzcZ14vmOFOIRje8VppOmQVKP9Pjd6MDl6E9yMIYIvtytPESEousV-3iORaseIk8pJYZzHoCX5d8elYZkvQ_BrQ7snaiNbSYbfRE0h_qNM4QxqoKqFfW5p1KDE_ci9RxLNm5NeJI_OXHi6Ju_cd_5xERnOjDxiwTz7CITf6Ku0U43AVEEU9K4VjOG9nRRgCYfh1P10JqYL_vyMw9SpI49vElUhHFH_hA5KIRMnL-e3IvJdlPDt-ZHOqR6FIwNwTNH_zp26VDRfOUaLgkTKWOCrVM9wyXz9zEKjY25PnsQ0czrYJ3cFt8ZPt4kGxmRwZJCd8Jk87DrhfjN6WwcLjV5G5eAO5JigytlbRU29OcdNGn2e2ugs-h1424EW1l-EEzXC1pCC2s-8AdrjdS7WwMsTJWkTcZCll65l-LsiqI6hHH1qF25nqA_F56y_5zkwFV5Pm6Z-y1tmsli-kfzqqQkgNjuXhUvXniYbBEdT9GE7Ud2_LM5koxYWY0gOiHRbdYnX2YGE2-fkcILON9IqGulAXan_8YTBZBYAWbAiVYYdHvMx3FN_-0LjxyZFlzo2EsLcfGDs7pMAEeutOz72MegsfmR8O73MhAbnlBYrMbOr8WPY22dVZQ9Sxm4cgcLxDDiYWS34YkDbYSwiWuOG0cZMOz-10Q1dbbKYQa8XXn1cFwP08QITTI-UpJyg04G7I5a-8qIJtw4Aok_qLk1xg_6v9Vrunhb6yehBOT-Pm6EZVM9_14a7cjx5VFMVaK6r8rn4uMQ1r9a2c6-klQKBk-m1Tb4tN-p_kRybhsPWuyDqdLauO4GNYxEwyBQh9aMhaeMOYgtZZ1L5IOS9lFxnsP3miXTNNeDcbV5QIdcQa0LPGp4ggS8kxwuXhqtuI3C1W6PB-icoS4dsrrWmB8fy5fvvmdHFCQfDgdDvfxVQZwmSDLD9bd6mEZecEpQKrNNrbim2KXEGHDYunAlkCrFHCJFV3cxPgs8fcWntx7xkY49nFWkSBN8J5vTX8l5gNJB9L7tBiCc6GH7xpHXD2tdgZmnj9PM5Cflg1tzBPVdG8Qu1h3HtVejXiMsaYjH9ya7FXlDaZxyUExfpd9vEJ_R2CLJCcAnHQCZPsvWfuqhCJm-hNPlZIToayU00lAmY5VwCb0OHUW5t4cm0WpkaF5PqSlWjlJEjyP2kFoTWi4gVAmkjrdinpVgY3s9NtRiK4f6mEXNFPCil8ufsM-w8vak1h_DWKooLkx-uoWed80-EhAZRuky-svDKJMsfzLvF1-gtVcSCYZdPjlWwgj32HS_Om_hL9g2jj74K7-P9-Z7b8Nf_eUEEtqnq9Up-t4SxX_EuSOyPM4AExdQGkYgoHm-vGo5rFnZjp-UaSI2FARlFIVY.LSecKZbLpqHCwI4WISSujQ");

            httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            httpClient.DefaultRequestHeaders.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "{{XAUTH_TRAVELPORT_ACCESSGROUP_1G}}");
            httpClient.DefaultRequestHeaders.Add("Accept-Version", "11");
            httpClient.DefaultRequestHeaders.Add("Content-Version", "11");

            // Format the payload
            var payload = TransformPayload(request);


            // Serialize payload
            var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            // Send the request
            var response = await httpClient.PostAsync("https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings", jsonContent);

            // Read response
            var responseBody = await response.Content.ReadAsStringAsync();

            // Handle unsuccessful responses
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Response Body: {responseBody}");
                throw new HttpRequestException($"Error: {response.StatusCode} - {responseBody}");
            }

            return responseBody;
        }

    }
}

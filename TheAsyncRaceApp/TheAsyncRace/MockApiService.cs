using System;
using System.Collections.Generic;
using System.Text;

namespace TheAsyncRace
{
    public class MockApiService
    {
        public MockApiService()
        {
            
        }

        public async Task<string> GetStringAsync(int id, CancellationToken token)
        {
            await Task.Delay(1000, token);
            return $"Data for {id}";
        }
    }
}

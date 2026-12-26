using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming.ThreadSynchronization
{
    internal class LearningSemaphoreSlim : IDemo
    {
        private HttpClient _httpClient = new HttpClient();
        private SemaphoreSlim _semaphoregate = new SemaphoreSlim(1);

        public void Demo()
        {
            Task.WaitAll(CallOtherAPI().ToArray());
        }

        public IEnumerable<Task> CallOtherAPI()
        {
            for (int i = 0; i < 100; i++)
            {
                yield return CallAPI();
            }
        }

        public async Task CallAPI()
        {
            await _semaphoregate.WaitAsync();
            try
            {
                var response = await _httpClient.GetAsync("https://someapiurl.com");

                Console.WriteLine(response.StatusCode);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                // Release w finally - inaczej po wyjątku pozostałe zadania czekałyby w nieskończoność.
                _semaphoregate.Release();
            }
        }
    }
}
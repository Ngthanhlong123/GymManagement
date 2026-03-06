using System.Security.Cryptography;
using System.Text;

namespace GymManagement.Services
{
    public class VnPayLibrary
    {
        private SortedDictionary<string, string> _requestData =
            new SortedDictionary<string, string>(StringComparer.Ordinal);

        private SortedDictionary<string, string> _responseData =
            new SortedDictionary<string, string>(StringComparer.Ordinal);

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
                _requestData[key] = value;
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
                _responseData[key] = value;
        }

        // ================= CREATE PAYMENT URL =================
        public string CreateRequestUrl(string baseUrl, string hashSecret)
        {
            var sortedParams = _requestData
                .Where(x => !string.IsNullOrEmpty(x.Value))
                .OrderBy(x => x.Key);

            var hashData = new StringBuilder();
            var query = new StringBuilder();

            foreach (var param in sortedParams)
            {
                hashData.Append($"{param.Key}={param.Value}&");
                query.Append($"{param.Key}={Uri.EscapeDataString(param.Value)}&");
            }

            hashData.Length--;
            query.Length--;

            string secureHash = HmacSHA512(hashSecret.Trim(), hashData.ToString());

            return $"{baseUrl}?{query}&vnp_SecureHash={secureHash}";
        }

        // ================= VALIDATE RETURN =================
        public bool ValidateSignature(string inputHash, string secretKey)
        {
            var sortedParams = _responseData
                .Where(x => x.Key != "vnp_SecureHash"
                         && x.Key != "vnp_SecureHashType"
                         && !string.IsNullOrEmpty(x.Value))
                .OrderBy(x => x.Key);

            var hashData = new StringBuilder();

            foreach (var param in sortedParams)
            {
                hashData.Append($"{param.Key}={param.Value}&");
            }

            hashData.Length--;

            string myHash = HmacSHA512(secretKey.Trim(), hashData.ToString());

            return myHash.Equals(inputHash, StringComparison.OrdinalIgnoreCase);
        }

        private string HmacSHA512(string key, string inputData)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(inputData);

            using var hmac = new HMACSHA512(keyBytes);
            var hashBytes = hmac.ComputeHash(inputBytes);

            return BitConverter.ToString(hashBytes)
                .Replace("-", "")
                .ToLower();
        }
    }
}
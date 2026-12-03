RateLimiting  - Rate limiting is a technique used to control the amount of incoming requests to an API within a specified time frame. 
It helps prevent abuse, ensures fair usage, and maintains the performance and availability of the service.

Rate Limiting is a traffic control mechanism used to protect APIs and backend services from abuse, excessive load, and traffic spikes by restricting 
incoming requests through strategies like Fixed Window, Sliding Window, Token Bucket, and Leaky Bucket based on business requirements

"In production systems, I prefer implementing rate limiting at API Gateway or Reverse Proxy level because it protects all downstream microservices 
centrally and improves overall system scalability and resilience."


💎 Why do we need rate limiting in APIs?

Mainly 5 reasons:
1. Protect APIs
Excessive traffic se API ko protect karna.

2. Prevent abuse
Example:
Login API
OTP API
Password reset API

Attacker repeatedly request nahi bhej sake.

3. Prevent DoS-like traffic
Huge number of requests application resources consume kar sakti hain.

4. Fair resource usage
Ek user entire system ke resources consume na kare.

5. Protect downstream services
Very important for your architecture.

💎 Why do we use Rate Limiting?

✅ Control traffic requests
✅ Prevent API abuse
✅ Protect backend services and databases
✅ Avoid server overload
✅ Ensure fair usage for all consumers
✅ Reduce infrastructure cost

💎 How does rate limiting work?
"There are multiple algorithms available. Based on business requirements, traffic pattern, and scalability needs we choose the appropriate algorithm."

1. Fixed Window

Example: 100 requests per minute.
If user sends 100 requests in 1 minute, next request gets blocked.
✅ Simple implementation
❌ Burst traffic issue

Example: 100 requests / minute
Window: 10:00:00 → 10:01:00
Allowed:100 requests
101st: 429 Too Many Requests
Next window: 10:01:00
Counter reset.
Problem
Boundary issue.
Example:
10:00:59 → 100 requests
10:01:00 → 100 requests

Technically: 200 requests in ~2 seconds

So fixed window can create traffic spikes around boundaries.

Interview phrase: Fixed window is simple and efficient, but it can suffer from boundary burst problems.

2. Sliding Window

Tracks requests continuously.
✅ More accurate
✅ Better user experience
✅ Prevents burst issue
❌ Slightly complex

Interview Keyword: "Provides smoother traffic distribution compared to Fixed Window."

3. Token Bucket

Bucket contains tokens.

Each request consumes one token.
Tokens are replenished periodically.
✅ Allows short bursts
✅ Most commonly used
✅ Cloud-friendly

Interview Keyword: "Token Bucket is ideal when occasional traffic spikes are expected."

💎 when do we need to implement rate limiting in our APIs?
We implement rate limiting when there is a risk that excessive requests can impact application performance, 
backend resources, database stability, or overall system availability

1. Public APIs

If APIs are exposed to external consumers or third-party partners.
Example: A payment partner accidentally sends 10,000 requests/minute.

Without rate limiting:
API Server Overload
Database Load Increase
Poor User Experience

2. Login APIs

To prevent brute force attacks.
Real Example: Allow only 5 login attempts per minute per IP/User.

Interviewer keywords:
Security
Brute Force Protection
Account Protection

3. OTP APIs

To stop OTP spam.
Example: User clicks "Resend OTP" continuously.
Rate Limit: Maximum 3 OTP requests in 10 minutes.

4. High-traffic APIs
Agar API ko bahut saare users call kar rahe hain:

1000 users -> ppointment API -> SQL Server

Agar sudden traffic spike aa gaya, toh API aur database overload ho sakte hain.

Rate limiting: 1000 requests -> Rate Limiter -> Allowed requests -> API

5. Sensitive APIs

Especially:

Login
OTP
Password Reset
Payment
Appointment Booking

Example:
POST /api/login
Agar attacker repeatedly login attempts kare:
1000 attempts/minute

Toh rate limiting:
5 attempts/minute/IP
jaisi policy laga sakti hai.

ASP.NET Core mein Rate Limiting

Ye tumhare interview ke liye very important hai.

Modern ASP.NET Core mein built-in rate limiting middleware available hai.

Conceptually:

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api-policy", limiterOptions =>
    {
        limiterOptions.PermitLimit = 100;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
    });
});

Then:

app.UseRateLimiter();

Controller/API par policy apply kar sakte ho.

Concept:

[EnableRateLimiting("api-policy")]

Exact configuration project/version requirements ke according change ho sakti hai, but interview mein architecture samjhana more important hai.
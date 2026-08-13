# Security coverage

No real API keys, passwords, tokens, or cloud credentials are committed.

## IaC Security

### CIS Benchmark
- Tool: Checkov / tfsec / kics
- Configuration: `infrastructure/terraform/main.tf`
- Evidence: KMS rotation, VPC flow logs, encrypted CloudWatch, RDS backups, IAM DB auth

### Open Firewall Rules
- `aws_security_group_rule` HTTPS 443 only for `0.0.0.0/0`
- App/DB groups are SG-to-SG

### Public Storage Access
- `aws_s3_bucket_public_access_block` all four flags true
- BucketOwnerEnforced

### Unencrypted Storage
- S3 SSE-KMS, RDS `storage_encrypted`, EBS `encrypted`

## SOC 2 Compliance

### Access Control
- Tool: roslyn sast / Semgrep
- Source: `BasicAuthHandler`, `AccessGuard`, `AdminController`
- Tests: `tests/CSharpTesting.SecurityTests/AccessControlTests.cs`
- Passwords stored as SHA-256 hashes compared with `CryptographicOperations.FixedTimeEquals`

### Change Management Testing
- `.github/CODEOWNERS`, pull request template, Dependabot, GitHub Actions

## Secret & Credential Scanning
- Tool: Gitleaks / detect-secrets / TruffleHog
- `.env.example` empty, `.gitignore` ignores `.env`
- Demo password only from `CSHARP_TESTING_DEMO_PASSWORD`

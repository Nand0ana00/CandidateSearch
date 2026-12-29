-- CandidateSearch tenant isolation verification.
-- Run after both tenant datasets have been imported.

\echo 'Tenant-wise candidate distribution'

SELECT
    "TenantId",
    COUNT(*) AS candidate_count
FROM "Candidates"
GROUP BY "TenantId"
ORDER BY "TenantId";

\echo 'Tenant-wise user distribution'

SELECT
    "TenantId",
    COUNT(*) AS user_count
FROM "Users"
GROUP BY "TenantId"
ORDER BY "TenantId";

\echo 'Candidates with missing tenant association'

SELECT COUNT(*) AS invalid_candidates
FROM "Candidates" c
LEFT JOIN "Tenants" t
    ON t."Id" = c."TenantId"
WHERE t."Id" IS NULL;

\echo 'Users with missing tenant association'

SELECT COUNT(*) AS invalid_users
FROM "Users" u
LEFT JOIN "Tenants" t
    ON t."Id" = u."TenantId"
WHERE t."Id" IS NULL;

\echo 'User and candidate tenant mismatches'

SELECT COUNT(*) AS tenant_mismatches
FROM "Users" u
JOIN "Candidates" c
    ON c."Id" = u."CandidateId"
WHERE u."TenantId" <> c."TenantId";

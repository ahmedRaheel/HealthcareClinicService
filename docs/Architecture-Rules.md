# Architecture rules

Architecture style: `OnionArchitecture`

| Rule | Description | Source | Forbidden dependency |
|---|---|---|---|
| ARCH001 | Domain must not depend on Application | `HealthcareClinicService.Domain` | `HealthcareClinicService.Application` |
| ARCH002 | Domain must not depend on Infrastructure | `HealthcareClinicService.Domain` | `HealthcareClinicService.Infrastructure` |
| ARCH003 | Domain must not depend on API | `HealthcareClinicService.Domain` | `HealthcareClinicService.Api` |
| ARCH004 | Application must not depend on API | `HealthcareClinicService.Application` | `HealthcareClinicService.Api` |
| ARCH005 | Infrastructure must not depend on API | `HealthcareClinicService.Infrastructure` | `HealthcareClinicService.Api` |
| ARCH006 | Controllers must not depend directly on repositories | `HealthcareClinicService.Api` | `.Repositories` |
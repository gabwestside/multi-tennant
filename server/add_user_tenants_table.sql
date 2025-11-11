-- SQL para adicionar tabela user_tenants ao banco master
-- Execute este script manualmente no banco de dados master

CREATE TABLE IF NOT EXISTS public."user_tenants" (
    "id" bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "identifier" uuid NOT NULL DEFAULT gen_random_uuid(),
    "application_user_id" bigint NOT NULL,
    "tenant_id" bigint NULL,
    "password_hash" character varying(500) NOT NULL,
    "role" character varying(50) NOT NULL DEFAULT 'Customer',
    "created_at" timestamp with time zone NOT NULL DEFAULT NOW(),
    "updated_at" timestamp with time zone NULL,
    "is_active" boolean NOT NULL DEFAULT true,
    "last_login_at" timestamp with time zone NULL,
    CONSTRAINT "FK_user_tenants_AspNetUsers_application_user_id" FOREIGN KEY ("application_user_id") 
        REFERENCES public."AspNetUsers"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_user_tenants_tenants_tenant_id" FOREIGN KEY ("tenant_id") 
        REFERENCES public."tenants"("id") ON DELETE CASCADE
);

-- Criar índices
CREATE UNIQUE INDEX IF NOT EXISTS "ix_user_tenants_identifier" ON public."user_tenants"("identifier");
CREATE INDEX IF NOT EXISTS "ix_user_tenants_role" ON public."user_tenants"("role");
CREATE INDEX IF NOT EXISTS "ix_user_tenants_tenant_id" ON public."user_tenants"("tenant_id");
CREATE UNIQUE INDEX IF NOT EXISTS "ix_user_tenants_user_tenant" ON public."user_tenants"("application_user_id", "tenant_id");

-- Marcar migration como aplicada
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20251108134637_InitialMasterDb', '8.0.0')
ON CONFLICT DO NOTHING;

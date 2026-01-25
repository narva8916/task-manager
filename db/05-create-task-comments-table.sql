-- Create TaskComments table for task collaboration
CREATE TABLE IF NOT EXISTS "task-manager"."TaskComments" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "TaskId" UUID NOT NULL,
    "UserId" UUID NOT NULL,
    "Comment" TEXT NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    
    -- Foreign keys
    CONSTRAINT fk_comments_task FOREIGN KEY ("TaskId") 
        REFERENCES "task-manager"."Tasks"("Id") ON DELETE CASCADE,
    CONSTRAINT fk_comments_user FOREIGN KEY ("UserId") 
        REFERENCES "task-manager"."Users"("Id") ON DELETE CASCADE
);

-- Create indexes
CREATE INDEX IF NOT EXISTS idx_comments_task ON "task-manager"."TaskComments"("TaskId");
CREATE INDEX IF NOT EXISTS idx_comments_user ON "task-manager"."TaskComments"("UserId");
CREATE INDEX IF NOT EXISTS idx_comments_created_at ON "task-manager"."TaskComments"("CreatedAt");

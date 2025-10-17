# Endpoints

## Topics
Controller base: `/api/v1/topics`

| Method | Endpoint                 | Description              | Notes                                                                                      | Security                |
|:------:|--------------------------|--------------------------|--------------------------------------------------------------------------------------------|-------------------------|
|  GET   | /api/v1/topics           | Get all available topics | This endpoint should be paged                                                              | None (public)           |
|  GET   | /api/v1/topics/{TopicId} | Get a specific topic     |                                                                                            | None (public)           |
|  POST  | /api/v1/topics           | Create a new topic       | This endpoint should record the user ID of the user that called it in the new Topic entity | Requires authentication |
|  PUT   | /api/v1/topics/{TopicId} | Update a topic           | This endpoint should check if the authenticated user is the topic owner                    | Requires authentication |
|  PUT   | /api/v1/topics/{TopicId} | Partially update a topic | This endpoint should check if the authenticated user is the topic owner                    | Requires authentication |
| DELETE | /api/v1/topics/{TopicId} | Delete a topic           | This endpoint should check if the authenticated user is the topic owner                    | Requires authentication |



## Ideas
Controller base: `/api/v1/topics/{TopicId}/ideas`

| Method | Endpoint                                       | Description                         | Notes                                                                                                                                                                                                                          | Security                |
|:------:|------------------------------------------------|-------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------|
|  GET   | /api/v1/topics/{TopicId}/ideas                 | Get all available ideas for a topic | This endpoint should be paged. Ideas should **not** include votes (or maybe if we implement caching we can include votes for cached ideas). It would be nice to have filters, like show only Active, Active and Approved, etc. | None (public)           |
|  GET   | /api/v1/topics/{TopicId}/ideas/{IdeaId}        | Get a specific idea                 | This endpoint should include the idea's vote count                                                                                                                                                                             | None (public)           |
|  POST  | /api/v1/topics/{TopicId}/ideas                 | Post a new idea to a topic          |                                                                                                                                                                                                                                | Requires authentication |
| PATCH  | /api/v1/topics/{TopicId}/ideas/{IdeaId}        | Patch an idea                       | This endpoint should only allow patching name and description **if and only if the idea has 0 votes**, and should check if the authenticated user is the idea owner                                                            | Requires authentication |
| PATCH  | /api/v1/topics/{TopicId}/ideas/{IdeaId}/status | Update an idea's status             | This endpoint should check if the authenticated user is the topic owner                                                                                                                                                        | Requires authentication |
| DELETE | /api/v1/topics/{TopicId}/ideas/{IdeaId}        | Delete an idea                      | This endpoint should check if the authenticated user is the topic owner                                                                                                                                                        | Requires authentication |



## Votes
Controller base: `/api/v1/topics/{TopicId}/Ideas/{IdeaId}/votes`

| Method | Endpoint                                          | Description                       | Notes                                                                                                                               | Security                |
|:------:|---------------------------------------------------|-----------------------------------|-------------------------------------------------------------------------------------------------------------------------------------|-------------------------|
|  GET   | /api/v1/topics/{TopicId}/Ideas/{IdeaId}/votes     | Get vote count for a topic's idea | This should just return vote counts and no idea/topic data                                                                          | None (public)           |
|  POST  | /api/v1/topics/{TopicId}/Ideas/{IdeaId}/votes     | Cast a vote for an idea           | This should check there's no other vote with the authenticated user's ID present for the idea, and if it is, return a HTTP Conflict | Requires authentication |
|  PUT   | /api/v1/topics/{TopicId}/Ideas/{IdeaId}/votes/@me | Update one's own vote             | This should check there's already a vote casted, and if not return a HTTP Not Found                                                 | Requires authentication |
| DELETE | /api/v1/topics/{TopicId}/Ideas/{IdeaId}/votes/@me | Delete one's own vote             | This should check there's already a vote casted, and if not return a HTTP Not Found                                                 | Requires authentication |



## Other things we could do
- [ ] Caching vote counts, invalidating caches when votes are POSTed (maybe just a simple in-memory Map?)
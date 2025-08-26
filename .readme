# Document Management 


## System Design

System design was drawnin exaclidraw here is a link
https://excalidraw.com/#json=Zm5tUPlFESOwgxYGCLjJF,LgJL2GruhbDO43-SHx1tTA

if the link does not work go straight to excalidraw and paste the content from DrawingMap.txt

### Key Decisions & Trade offs
- Have two seperate services, one which contains the API and the other which has the async jobs. (Seperation of roles) 
- Not uploading files from the API, have the user perform it directly with the blob storage. () More standard practice then decision
- Reuse the scanner from blob storage to save dev work
- Use a service bus aswell as event grid, Allows us to track and replay failed messaged.
- Move sae files to different files share, we dont want potentially malicous files sharing the same blob storage
- Use of ACL to control acces to items, this adds some complexity but allows us to give teams and users different visibility.
- Use of an identity provider instead of custom logic is safer and quicker
- Cron jobs can be run at a cadence to clean up stale data
- Signal R can be used to give realtime notifications if users are active once a notification is triggered
- Chose an SQLDB as the data is fairly structured
- We could split the Core API into mirocservices, but in order to reduce devops overhead less services to maintain is less work


### Deployment Strategy
Deployment strategy can be split into two types:
#### Deploying code to the two services Core.API and Core.Triggers
This is deploying code into App services and cant be done from a pipeline either in github, gitlab etc. With some stages like build, test, deploy, smoke test, build documents. 

#### Deploying services (Providioning)
THis can be done with pipelines again but this time using terraform and hashicorp to track the state files, Plan, Review, Apply 




## POC
The POC is built using c# dotnet version 9. It has all the datastores "mocked" as in memory data stores to allow it to be built as a POC which allows everything to run locally. As a result data is not persisted between executions. Obviously if it was not a POC we would have different datastores to persist the state.

- In order to get everyhting working in under 2 hours and demostrable all data stores are in memory
- The deduplication worker is not in a different service (as shown in the system design) as to have this demonstrable I need them to share memory other wise it will not get triggered.
- Instead of mocking authentication, there is no JWT validation it just ensures you are using the right SAS token


### Running
- If you want to run it locally clone this project, open the solution file which is in DocumentManagementPOC.API with visual studio which has dotnet 9 running build and run. 
- Then you can use the postman pack in the tests section to run requests
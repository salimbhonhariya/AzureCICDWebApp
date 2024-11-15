// See https://aka.ms/new-console-template for more information
using ADotNet.Clients;
using ADotNet.Models.Pipelines.AdoPipelines.AspNets;
using ADotNet.Models.Pipelines.AdoPipelines.AspNets.Tasks.DotNetExecutionTasks;
using ADotNet.Models.Pipelines.AdoPipelines.AspNets.Tasks.UseDotNetTasks;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks.SetupDotNetTaskV1s;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks.SetupDotNetTaskV3s;

Console.WriteLine("Hello, World!");


var aDotNetClient = new ADotNetClient();

var githubPipeline = new GithubPipeline
{
    Name = "Github",

    OnEvents = new Events
    {
        Push = new PushEvent
        {
            Branches = new string[] { "master" }
        },

        PullRequest = new PullRequestEvent
        {
            Branches = new string[] { "master" }
        }
    },

    Jobs = new Dictionary<string, Job>
      {
          {
              "build",
              new Job
              {
                  RunsOn = BuildMachines.Windows2019,

                  Steps = new List<GithubTask>
                  {
                      new CheckoutTaskV2
                      {
                          Name = "Check out"
                      },

                      //new SetupDotNetTaskV1
                      //{
                      //    Name = "Setup .Net",

                      //    TargetDotNetVersion = new TargetDotNetVersion
                      //    {
                      //        DotNetVersion = "6.0.100-rc.1.21463.6",
                      //        IncludePrerelease = true
                      //    }
                      //},

                        new SetupDotNetTaskV1
                      {
                          Name = "Setup .Net",

                          TargetDotNetVersion = new TargetDotNetVersion
                          {
                              DotNetVersion = "4.7.2",
                              IncludePrerelease = true
                          }
                      },

                      new RestoreTask
                      {
                          Name = "Restore"
                      },

                      new DotNetBuildTask
                      {
                          Name = "Build"
                      },

                      new TestTask
                      {
                          Name = "Test"
                      }
                  }
              }
          }
      }
};

string buildScriptPath = "../../../../.github/workflows/dotnet.yml";
string directoryPath = Path.GetDirectoryName(buildScriptPath);

if (!Directory.Exists(directoryPath))
{
    Directory.CreateDirectory(directoryPath);
}

aDotNetClient.SerializeAndWriteToFile(githubPipeline, path: buildScriptPath);
//var adoClient = new ADotNetClient();

//var aspNetPipeline = new AspNetPipeline
//{
//    TriggeringBranches = new List<string>
//      {
//          "master"
//      },

//    VirtualMachinesPool = new VirtualMachinesPool
//    {
//        VirtualMachineImage = VirtualMachineImages.Windows2019,
//    },

//    ConfigurationVariables = new ConfigurationVariables
//    {
//        BuildConfiguration = BuildConfiguration.Release
//    },

//    Tasks = new List<BuildTask>
//      {
//          new UseDotNetTask
//          {
//              DisplayName = "Use DotNet 6.0",

//              Inputs = new UseDotNetTasksInputs
//              {
//                  Version = "6.0.100-preview.3.21202.5",
//                  IncludePreviewVersions = true,
//                  PackageType = PackageType.sdk
//              }
//          },
//             new UseDotNetTask
//          {
//              DisplayName = "Use DotNet 4.7.2",

//              Inputs = new UseDotNetTasksInputs
//              {
//                   Version = "4.7.2",
//                    IncludePreviewVersions = true,
//                  PackageType = PackageType.sdk
//              }
//          },


//          new DotNetExecutionTask
//          {
//              DisplayName = "Restore",

//              Inputs = new DotNetExecutionTasksInputs
//              {
//                  Command = Command.restore,
//                  FeedsToUse = Feeds.select
//              }
//          },

//          new DotNetExecutionTask
//          {
//              DisplayName = "Build",

//              Inputs = new DotNetExecutionTasksInputs
//              {
//                  Command = Command.build,
//              }
//          },

//          new DotNetExecutionTask
//          {
//              DisplayName = "Test",

//              Inputs = new DotNetExecutionTasksInputs
//              {
//                  Command = Command.test,
//                  Projects = "**/*Unit*.csproj"
//              }
//          },

//          new DotNetExecutionTask
//          {
//              DisplayName = "Publish",

//              Inputs = new DotNetExecutionTasksInputs
//              {
//                  Command = Command.publish,
//                  PublishWebProjects = true
//              }
//          }
//      }
//};

//adoClient.SerializeAndWriteToFile(aspNetPipeline, "../../../../azure-pipelines.yaml");

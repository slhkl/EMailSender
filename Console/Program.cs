using Microsoft.Extensions.Configuration;

var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var config = builder.Build();

EMailSender eMailSender = new EMailSender(config);

await eMailSender.SendMailAsync(config["EmailSettings:To"], config["EmailSettings:Subject"], config["EmailSettings:Body"]);

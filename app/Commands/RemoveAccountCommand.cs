using System.Data.Common;
using System.Net;

namespace Verademo.Commands
{
    public class RemoveAccountCommand : BlabberCommandBase, IBlabberCommand
    {
        public RemoveAccountCommand(DbConnection connect)
        {
            this.connect = connect;
        }

        public void Execute(string blabberUsername)
        {
            var sqlQuery = "DELETE FROM listeners WHERE blabber=@Username OR listener=@Username;";
            logger.Info(sqlQuery);
            DbCommand action;
            action = connect.CreateCommand();
            action.CommandText = sqlQuery;

            var parameter = action.CreateParameter();
            parameter.ParameterName = "@Username";
            parameter.Value = blabberUsername;
            action.Parameters.Add(parameter);

            action.ExecuteNonQuery();

            sqlQuery = "SELECT blab_name FROM users WHERE username = @Username";
            var sqlStatement = connect.CreateCommand();
            sqlStatement.CommandText = sqlQuery;
            logger.Info("SELECT blab_name FROM users WHERE username = " + WebUtility.UrlEncode(blabberUsername));

            var usernameParam = sqlStatement.CreateParameter();
            usernameParam.ParameterName = "@Username";
            usernameParam.Value = blabberUsername;
            sqlStatement.Parameters.Add(usernameParam);

            var result = sqlStatement.ExecuteScalar();

            /* START BAD CODE */
            var removeEvent = "Removed account for blabber " + result;
            sqlQuery = "INSERT INTO users_history (blabber, event) VALUES (@Blabber, @Event)";
            logger.Info("INSERT INTO users_history (blabber, event) VALUES (" + WebUtility.UrlEncode(blabberUsername) + ", " + WebUtility.UrlEncode(removeEvent) + ")");
            sqlStatement.CommandText = sqlQuery;
            sqlStatement.Parameters.Clear();

            var blabberParam = sqlStatement.CreateParameter();
            blabberParam.ParameterName = "@Blabber";
            blabberParam.Value = blabberUsername;
            sqlStatement.Parameters.Add(blabberParam);

            var eventParam = sqlStatement.CreateParameter();
            eventParam.ParameterName = "@Event";
            eventParam.Value = removeEvent;
            sqlStatement.Parameters.Add(eventParam);

            sqlStatement.ExecuteNonQuery();

            sqlQuery = "DELETE FROM users WHERE username = @Username";
            logger.Info("DELETE FROM users WHERE username = " + WebUtility.UrlEncode(blabberUsername));
            sqlStatement.CommandText = sqlQuery;
            sqlStatement.Parameters.Clear();

            var deleteUsernameParam = sqlStatement.CreateParameter();
            deleteUsernameParam.ParameterName = "@Username";
            deleteUsernameParam.Value = blabberUsername;
            sqlStatement.Parameters.Add(deleteUsernameParam);

            sqlStatement.ExecuteNonQuery();
            /* END BAD CODE */
        }
    }
}
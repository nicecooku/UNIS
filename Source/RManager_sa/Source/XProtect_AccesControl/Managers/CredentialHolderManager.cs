using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using XProtect_AccesControl.Plugin;
using XProtect_AccesControl.Resources;
using VideoOS.Platform.AccessControl.Plugin;
using XProtect_AccesControl.Reference;
using System.Drawing;
using System.IO;
using VideoOS.Platform;
using System.Reflection;

namespace XProtect_AccesControl.Managers
{
    /// <summary>
    /// Manages card holders, their credentials and card numbers.<br>
    /// A cache mechanism should be implemented, as the GetCredentialHolder will be called
    /// many times during Smart Client operations.<br>
    /// If the Access Control system has images of each card holder, these images should be 
    /// fetched and cached as well.  They will be displyed in the preview window when an event with a xx property is selected.
    /// </summary>
    public class CredentialHolderManager : ACCredentialHolderManager
    {
        //private ISystem _system;
        private AccessControlSystem _system;

        /// <summary>
        /// Return true to enable that credential holder images can be set/changed in the XProtect management client.
        /// </summary>
        public override bool CredentialHolderImageOverrideEnabled
        {
            //get
            //{
            //    throw new NotImplementedException("CredentialHolderImageOverrideEnabled");
            //}
            get { return true; }
        }

        /// <summary>
        /// Return true if the plugin supports searching for credential holder.
        /// </summary>
        public override bool CredentialHolderSearchSupported
        {
            //get
            //{
            //    throw new NotImplementedException("CredentialHolderSearchSupported");
            //}
            get { return true; }
        }

        //internal XProtect_AccessControlCredentialHolderManager(ISystem system)
        internal CredentialHolderManager(AccessControlSystem system)
        {
            _system = system;
        }

        public void Close()
        {
            //ACCredentialHolder
        }

        /// <summary>
        /// Get specified credential holder.<br>
        /// This is usually the result of the FireCredentialHoldersChanged event,
        /// which is fired by the periodic credential holder update.
        /// Therefore the cache is always used to find the result.
        /// </summary>
        /// <param name="credentialHolderId"></param>
        /// <returns></returns>
        public override ACCredentialHolder GetCredentialHolder(string credentialHolderId)
        {
          
            //Guid userId = Guid.Empty;

            //if (Guid.TryParse(credentialHolderId, out userId))
            if (!string.IsNullOrEmpty(credentialHolderId))
            {
                int nUserID = Convert.ToInt32(credentialHolderId);
                // Retrieve user info from Demo
                //UserDescriptor user = _system.Managers.ConnectionManager.GetUser(userId);
                UserDescriptor user = _system.Managers.ConnectionManager.GetUser(nUserID);
                if (user != null)
                {
                    Bitmap image = null;
                    if (user.Picture != null)
                        image = new Bitmap(Image.FromStream(new MemoryStream(user.Picture))); // Make a copy of the image to avoid GDI+ problems due to disposed buffers
                    List<ACProperty> properties = new List<ACProperty>();
                    if (!string.IsNullOrWhiteSpace(user.Department))
                        properties.Add(new ACProperty("Department", user.Department));
                    if (!string.IsNullOrWhiteSpace(user.CardId))
                        properties.Add(new ACProperty("Card Id", user.CardId));
                    if (!string.IsNullOrWhiteSpace(user.Department))
                        properties.Add(new ACProperty("Expiry date", user.ExpiryDate.ToLongDateString()));

                    ACCredentialHolder credentialHolder = new ACCredentialHolder(credentialHolderId, user.UserName, user.Roles ?? new string[] { }, image, properties);
                    return credentialHolder;
                }
            }
            return null;
        }

        /// <summary>
        /// Get the credential holder, that match the specified search string.
        /// The cache is updated, if it's more than a minute old.
        /// Normally the cache is only updated once every 10 minutes.
        /// </summary>
        /// <param name="searchString"></param>
        /// <param name="searchLimit"></param>
        /// <returns></returns>
        public override ACCredentialHolderSearchResults SearchCredentialHolders(string searchString, int searchLimit)
        {
           

            List<ACCredentialHolderSearchResult> acCredentialHolderSearchResult = new List<ACCredentialHolderSearchResult>();
            UserDescriptor[] users = _system.Managers.ConnectionManager.SearchUser(searchString);
            bool partialResult = false;
            if (users != null)
            {
                acCredentialHolderSearchResult = new List<UserDescriptor>(users).ConvertAll(x => new ACCredentialHolderSearchResult(x.UserId.ToString(), x.UserName, x.Roles ?? new string[] { }));
                if (acCredentialHolderSearchResult.Count > searchLimit)
                {
                    acCredentialHolderSearchResult.RemoveRange(searchLimit, acCredentialHolderSearchResult.Count - searchLimit);
                    partialResult = true;
                }
            }
            return new ACCredentialHolderSearchResults(acCredentialHolderSearchResult.ToArray(), partialResult);
        }

        public void OnUserChangedEvent(UserChangedEvent evt)
        {
           
            // Spawn thread to retrieve new credentialholder information
            ThreadPool.QueueUserWorkItem(this.UpdateCredentialHolder, evt);
        }

        private void UpdateCredentialHolder(object state)
        {
         

            UserChangedEvent userChangedEvent = state as UserChangedEvent;
            if (userChangedEvent != null)
            {
                ACCredentialHolder credentialHolder = GetCredentialHolder(userChangedEvent.UserId.ToString());
                if (credentialHolder != null)
                {
                    FireCredentialHoldersChanged(new List<ACCredentialHolder>() { credentialHolder });
                }
            }
        }






    }
}

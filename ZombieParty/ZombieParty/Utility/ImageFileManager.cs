using Microsoft.AspNetCore.Hosting;
using ZombieParty.Models;

namespace ZombieParty.Utility
{
    public class ImageFileManager : IImageFileManager
    {
        private readonly IWebHostEnvironment webHostEnvironment; //Ajout DI pour IWebHostEnvironment afin de pouvoir l'utiliser dans la classe ImageFileManager

        public ImageFileManager(IWebHostEnvironment webHostEnvironment) //Ajout DI pour IWebHostEnvironment afin de pouvoir l'utiliser dans la classe ImageFileManager
        {
            this.webHostEnvironment = webHostEnvironment;
        }

        public string? UploadImage(IFormCollection form, bool edit, string? oldImagePath = null)
        {
            // Vous devez copier la logique du contrôleur à cet endroit
            // Début du code qui doit être déplacer dans ImageFileManager
            var files = form.Files; //nouvelle image récupérée

            if (files.Count > 0)
            {
                // Il faut utiliser la DI pour obtenir webHostEnvironment
                string webRootPath = webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid().ToString();// Nom fichier généré, unique
                var uploads = webRootPath + AppConstants.ImagePath;// chemin pour les image
                var extension = Path.GetExtension(files[0].FileName); // extraire l'extension du fichier

                // Créer un cannal pour transférer le fichier 
                using (var filesStreams = new FileStream(uploads + fileName + extension, FileMode.Create))
                {
                    files[0].CopyTo(filesStreams);
                }

                // Je supprime l'ancien fichier si c'est une édition
                if (edit && !string.IsNullOrWhiteSpace(oldImagePath))
                {
                    try
                    {
                        System.IO.File.Delete(uploads + oldImagePath);
                    }
                    catch { }
                }

                // Il faudra retourner la valeur dans notre nouvelle fonction/il faudra retourner le résultat et non pas l’assigner à Zombie.Image, qui n’est pas disponible dans la classe ImageFileManager.
                //zombie.Image = fileName + extension;
                return fileName + extension;
                //Pourquoi? Parce que ImageFileManager ne connaît pas l'objet zombie. Son seul travail est de gérer les fichiers et de retourner le nom de l'image.
            }
            // Fin du code qui doit être déplacer dans ImageFileManager

            // Vous devez retourner fileName + extension quand files.Count est plus grand que 0 

            // Sinon on retourne l’ancien imagePath
            return oldImagePath;
        }
    }

}

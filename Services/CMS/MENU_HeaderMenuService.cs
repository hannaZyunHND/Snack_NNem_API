using Snack_NNem_BE.DTOs.CMS.MENU_HeaderMenus;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.MENU_HeaderMenus;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IMENU_HeaderMenuService
    {
        Task<MENU_HeaderMenu> CreateWithFileAsync(MENU_HeaderMenuCreateWithFileRequestDTO request, CancellationToken cancellationToken);
        Task<MENU_HeaderMenu?> UpdateWithFileAsync(MENU_HeaderMenuUpdateWithFileRequestDTO request, CancellationToken cancellationToken);
    }

    public class MENU_HeaderMenuService : IMENU_HeaderMenuService
    {
        private readonly IMENU_HeaderMenuRepository _menuHeaderMenuRepository;
        private readonly IUploadService _uploadService;

        public MENU_HeaderMenuService(
            IMENU_HeaderMenuRepository menuHeaderMenuRepository,
            IUploadService uploadService)
        {
            _menuHeaderMenuRepository = menuHeaderMenuRepository;
            _uploadService = uploadService;
        }

        public async Task<MENU_HeaderMenu> CreateWithFileAsync(MENU_HeaderMenuCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var created = new MENU_HeaderMenu
            {
                Name = request.Name,
                Url = request.Url,
                ParentId = request.ParentId
            };

            if (request.iconFile != null)
            {
                var uploaded = await _uploadService.UploadSingleAsync(request.iconFile, cancellationToken);
                if (uploaded.Success == true)
                {
                    created.pathIcon = uploaded.Data?.ImageUrl;
                }
            }

            return await _menuHeaderMenuRepository.CreateAsync(created);
        }

        public async Task<MENU_HeaderMenu?> UpdateWithFileAsync(MENU_HeaderMenuUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var target = await _menuHeaderMenuRepository.GetByIdAsync(request.Id);
            if (target == null) return null;

            target.Name = request.Name;
            target.Url = request.Url;
            target.ParentId = request.ParentId;

            var nextPathIcon = request.currentIconPath;
            if (request.newerIconFile != null)
            {
                var uploaded = await _uploadService.UploadSingleAsync(request.newerIconFile, cancellationToken);
                if (uploaded.Success == true)
                {
                    nextPathIcon = uploaded.Data?.ImageUrl;
                }
            }

            target.pathIcon = nextPathIcon;
            return await _menuHeaderMenuRepository.UpdateAsync(target);
        }
    }
}


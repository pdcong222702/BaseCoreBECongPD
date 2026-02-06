using BaseApplication.Commands;
using BaseApplication.Exceptions;
using BaseApplication.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseApi.Base
{
    [ApiController]
    public class BaseCrudApiController
         <TGetAllQuery,
        TGetByIdQuery,
        TCreateCommand,
        TUpdateCommand,
        TDeleteCommand> : BaseApiController
        where TGetAllQuery : GetAllQuery
        where TGetByIdQuery : GetByIdQuery
        where TCreateCommand : class
        where TUpdateCommand : class
        where TDeleteCommand : DeleteCommand
    {
        #region GetAll 
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <param name="page">default = 1, lựa chọn page hiển thị</param>
        /// <param name="page_size"> cấu hình số dòng trả ra trong 1 page </param>
        /// <param name="sort">  sort = { field:value }</param>
        /// <param name="filter"> filter = { field:value }</param>
        /// <param name="search">Từ khóa tìm kiếm </param>
        /// <param name="is_select_data">Từ khóa tìm kiếm </param>
        /// <returns></returns>
        [HttpGet]
        [Route("")]
        public async Task<ActionResult> GetAll([FromQuery] TGetAllQuery query)
        {
            try
            {
                var result = await Mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                var err = ErrorCtr.ExtractErrorInfo(ex);
                return StatusCode(Convert.ToInt32(err.errorCode), err.errors);
            }
        }
        #endregion


        #region GetbyId
        /// <summary>
        /// Lấy thông tin 1 bản ghi
        /// </summary>
        /// <param name="id">là id của bản ghi</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById([FromRoute] TGetByIdQuery query)
        {
            try
            {
                var result = await Mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                var err = ErrorCtr.ExtractErrorInfo(ex);
                return StatusCode(Convert.ToInt32(err.errorCode), err.errors);
            }

        }
        #endregion

        #region Create
        /// <summary>
        /// Thêm mới bản ghi
        /// </summary>
        /// <param name="obj">object dạng json chứa dữ liệu thêm mới</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Create(TCreateCommand request)
        {
            try
            {
                var result = await Mediator.Send(request);
                return Created("", result);
            }
            catch (Exception ex)
            {
                var err = ErrorCtr.ExtractErrorInfo(ex);
                return StatusCode(Convert.ToInt32(err.errorCode), err.errors);
            }
        }
        #endregion
        #region Update
        /// <summary>
        /// Cập nhật bản ghi
        /// </summary>
        /// <param name="obj">object dạng json chứa dữ liệu cập nhật</param>
        /// <param name="id">id của bản ghi</param>
        /// <returns></returns>
        [HttpPut("{id}")]

        public async Task<ActionResult> Update(TUpdateCommand request)
        {
            try
            {
                var result = await Mediator.Send(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                var err = ErrorCtr.ExtractErrorInfo(ex);
                return StatusCode(Convert.ToInt32(err.errorCode), err.errors);
            }
        }
        #endregion

        #region Delete
        /// <summary>
        /// Xóa 1 bản ghi
        /// </summary>
        /// <param name="id">id của bản ghi</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}")]
        public async Task<ActionResult> Delete([FromRoute] TDeleteCommand request)
        {
            try
            {
                var result = await Mediator.Send(request);
                return NoContent();
            }
            catch (Exception ex)
            {
                var err = ErrorCtr.ExtractErrorInfo(ex);
                return StatusCode(Convert.ToInt32(err.errorCode), err.errors);
            }

        }
        #endregion
    }
}

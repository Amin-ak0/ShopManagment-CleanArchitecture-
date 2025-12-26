using Application.Features.Dtos;
using Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Orders.Queries.GetAllOrders
{
    public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderItemRepository _orderItemRepo;
        private readonly IProductRepository _productRepo;

        public GetAllOrdersQueryHandler(
            IOrderRepository orderRepo,
            IOrderItemRepository itemRepo,
            IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = itemRepo;
            _productRepo = productRepo;
        }
        public async Task<List<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
        {
            var orders = await _orderRepo.GetAllAsync();

            var result = new List<OrderDto>();
            
            foreach (var order in orders)
            {
                var items = await _orderItemRepo.GetByOrderIdAsync(order.Id);

                var dto = new OrderDto
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice,
                    Items = new List<OrderItemDto>()
                };

                foreach (var item in items)
                {
                    var product = await _productRepo.GetByIdAsync(item.ProductId);

                    dto.Items.Add(new OrderItemDto
                    {
                        ProductId = item.ProductId,
                        ProductName = product.Name,
                        Price = item.Price,
                        Quantity = item.Quantity
                    });
                }

                result.Add(dto);
            }

            return result;



        }
    }
}

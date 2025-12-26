using Application.Features.Dtos;
using Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Orders.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderItemRepository _orderItemRepo;
        private readonly IProductRepository _productRepo;

        public GetOrderByIdQueryHandler(
            IOrderRepository orderRepo,
            IOrderItemRepository itemRepo,
            IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = itemRepo;
            _productRepo = productRepo;
        }

        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetByIdAsync(request.Id);
            if (order == null)
                throw new Exception("Order not found.");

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

            return dto;
        }

    }
}

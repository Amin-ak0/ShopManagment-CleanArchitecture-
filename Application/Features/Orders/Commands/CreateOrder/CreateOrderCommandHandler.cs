using Application.Interfaces;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IProductRepository _productRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderItemRepository _itemRepo;

        public CreateOrderCommandHandler(IProductRepository productRepo
            , IOrderRepository orderRepo
            , IOrderItemRepository itemRepo)
        {
            _productRepo = productRepo;
            _orderRepo = orderRepo;
            _itemRepo = itemRepo;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {

            var order = new Order();

            foreach (var item in request.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null)
                    throw new Exception("Product not found.");

                product.DecreaseStock(item.Quantity);
                await _productRepo.UpdateAsync(product);

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = product.Price
                };

                order.Items.Add(orderItem);
            }

            await _orderRepo.AddAsync(order);

            foreach (var item in order.Items)
            {
                await _itemRepo.AddAsync(item);
            }

            return order.Id;

        }
    }
}
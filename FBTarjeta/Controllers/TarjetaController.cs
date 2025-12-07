using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FBTarjeta.Data;
using FBTarjeta.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FBTarjeta.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TarjetaController : ControllerBase
	{
		private readonly AplicacionDbContext _context;

		public TarjetaController(AplicacionDbContext context)
		{
			_context = context;
		}

		// GET: api/Tarjeta
		[HttpGet]
		public async Task<ActionResult<IEnumerable<TarjetaCredito>>> Get()
		{
			try
			{
				var listTarjetas = await _context.TarjetasCredito.ToListAsync();
				return Ok(listTarjetas);
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		// GET api/Tarjeta/5
		[HttpGet("{id}")]
		public async Task<ActionResult<TarjetaCredito>> Get(int id)
		{
			try
			{
				var tarjeta = await _context.TarjetasCredito.FindAsync(id);

				if (tarjeta == null)
				{
					return NotFound($"No se encontró tarjeta con ID {id}");
				}

				return Ok(tarjeta);
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		// POST api/Tarjeta
		[HttpPost]
		public async Task<ActionResult<TarjetaCredito>> Post([FromBody] TarjetaCredito tarjeta)
		{
			try
			{
				// Validaciones básicas
				if (!ModelState.IsValid)
				{
					return BadRequest(ModelState);
				}

				_context.TarjetasCredito.Add(tarjeta);
				await _context.SaveChangesAsync();

				return CreatedAtAction(nameof(Get), new { id = tarjeta.Id }, tarjeta);
			}
			catch (Exception ex)
			{
				return BadRequest($"Error al crear tarjeta: {ex.Message}");
			}
		}

		// PUT api/Tarjeta/5
		[HttpPut("{id}")]
		public async Task<IActionResult> Put(int id, [FromBody] TarjetaCredito tarjeta)
		{
			try
			{
				if (id != tarjeta.Id)
				{
					return BadRequest("El ID no coincide");
				}

				if (!ModelState.IsValid)
				{
					return BadRequest(ModelState);
				}

				_context.Entry(tarjeta).State = EntityState.Modified;
				await _context.SaveChangesAsync();

				return NoContent();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!TarjetaExists(id))
				{
					return NotFound();
				}
				else
				{
					throw;
				}
			}
			catch (Exception ex)
			{
				return BadRequest($"Error al actualizar tarjeta: {ex.Message}");
			}
		}

		// DELETE api/Tarjeta/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			try
			{
				var tarjeta = await _context.TarjetasCredito.FindAsync(id);
				if (tarjeta == null)
				{
					return NotFound($"No se encontró tarjeta con ID {id}");
				}

				_context.TarjetasCredito.Remove(tarjeta);
				await _context.SaveChangesAsync();

				return NoContent();
			}
			catch (Exception ex)
			{
				return BadRequest($"Error al eliminar tarjeta: {ex.Message}");
			}
		}

		private bool TarjetaExists(int id)
		{
			return _context.TarjetasCredito.Any(e => e.Id == id);
		}
	}
}